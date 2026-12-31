using System.Security.Claims;
using System.Text.Json;
using AngbandOS.Core.Interface;
using AngbandOS.Core.Interface.Configuration;
using AngbandOS.Core.Interface.Metadata;
using AngbandOS.PersistentStorage;
//using AngbandOS.PersistentStorage.Sql.Entities;
using AngbandOS.Web.Interface;
using AngbandOS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace AngbandOS.Web.Controllers
{
    [Route("apiv1")]
    [ApiController]
    [Produces("application/json")]
    public class GamesController : ControllerBase
    {
        private readonly GameService GameService;
        private readonly IWebPersistentStorage PersistentStorage;
        private readonly UserManager<ApplicationUser> UserManager;
        private readonly IConfiguration Configuration;

        public GamesController(
            IConfiguration configuration,
            UserManager<ApplicationUser> userManager,
            IWebPersistentStorage persistentStorage,
            GameService gameService
        )
        {
            GameService = gameService;
            PersistentStorage = persistentStorage;
            UserManager = userManager;
            Configuration = configuration;
        }

        [HttpGet]
        [Route("games")]
        [Produces("application/json")]
        [AllowAnonymous]
        public ActionResult<ActiveGameDetails[]> GetActiveGames()
        {
            ActiveGameDetails[] activeGames = GameService.GetActiveGames();
            return Ok(activeGames);
        }

        [HttpGet]
        [Route("saved-games")]
        [Produces("application/json")]
        [Authorize]
        public async Task<ActionResult<AvailableGames>> GetSavedGames()
        {
            string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
            if (emailAddress == null)
                return Unauthorized();

            ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
            if (user == null)
                return Unauthorized();
            AvailableGames availableGames = await PersistentStorage.ListGamesAsync(user.Id);
            availableGames.SavedGames = availableGames.SavedGames.OrderByDescending(s => s.IsAlive).ThenByDescending(s => s.SavedDateTime).ToArray();
            return Ok(availableGames);
        }

        [HttpDelete]
        [Route("saved-games/{id}")]
        [Produces("application/json")]
        [Authorize]
        public async Task<ActionResult<AvailableGames>> DeleteSavedGame([FromRoute] string id)
        {
            string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
            if (emailAddress == null)
                return Unauthorized();

            ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
            if (user == null)
                return Unauthorized();

            if (await PersistentStorage.DeleteGameAsync(id, user.Id))
            {
                AvailableGames availableGames = await PersistentStorage.ListGamesAsync(user.Id);
                return Ok(availableGames);
            }
            else
                return NotFound();
        }

        [HttpDelete]
        [Route("game-recoveries/{gameReplayId}")]
        [Produces("application/json")]
        [Authorize]
        public async Task<ActionResult<AvailableGames>> DeleteGameRecovery([FromRoute] int gameReplayId)
        {
            string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
            if (emailAddress == null)
                return Unauthorized();

            ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
            if (user == null)
                return Unauthorized();

            if (await PersistentStorage.DeleteGameRecoveryAsync(gameReplayId, user.Id))
            {
                AvailableGames availableGames = await PersistentStorage.ListGamesAsync(user.Id);
                return Ok(availableGames);
            }
            else
                return NotFound();
        }

        [HttpDelete]
        [Route("games/{connectionId}")]
        [Produces("application/json")]
        [Authorize]
        public ActionResult KillActiveGame([FromRoute] string connectionId)
        {
            string customRoleClaimType = Configuration["CustomRoleClaimType"];
            bool isAdministrator = User == null ? false : User.HasClaim(customRoleClaimType, "administrator");
            if (!isAdministrator)
                return Unauthorized();

            if (GameService.KillGame(connectionId))
                return Ok();
            else
                return Conflict();
        }

        //#region Configuration Designer



        [HttpGet]
        [Route("configurations/default")]
        [Produces("application/json")]
        [ResponseCache(Duration = 600, Location = ResponseCacheLocation.Any, NoStore = false)]
        public ActionResult<GameConfiguration> GetGameConfiguration()
        {
            string connectionString = Configuration["ConnectionString"];

            // Create a new instance of the Sql persistent storage so that concurrent games do not interfere with each other.
//            SqlGameConfigurationPersistentStorage gameConfigurationPersistentStorage = new SqlGameConfigurationPersistentStorage(connectionString);

//            GameConfiguration gameConfiguration = gameConfigurationPersistentStorage.LoadConfiguration(null, "");
            GameConfiguration gameConfiguration = new GamePacks.Cthangband.CthangbandGameConfiguration();

            // We do not want the clients to have the properties automatically camel-cased.  They won't be aligned with the Metadata.  We also have to ensure tuple-fields get serialized.
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                IncludeFields = true
            };

            return new JsonResult(gameConfiguration, jsonOptions);
        }

        /// <summary>
        /// Saves a game pack under the given name for the signed-in user. Never overwrites an existing pack.
        /// </summary>
        /// <returns>200 if saved; 400 if the name is empty or over 50 characters; 409 if the name is reserved or already used by this user.</returns>
        [HttpPost]
        [Route("configurations/{name}")]
        [Authorize]       
        public async Task<ActionResult> SaveGameConfiguration([FromRoute] string name, [FromBody] JsonElement body)
        {
            string connectionString = Configuration["ConnectionString"];
            //identify user
            string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
            if (emailAddress == null)
                return Unauthorized();

            ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
            if (user == null)
                return Unauthorized();

            //validate name
            name = name.Trim();
            if (name.Length == 0 || name.Length > 50)
            {
                return BadRequest("Game pack names must be 1 to 50 characters.");
            }
            if (name.Equals("Cthangband", StringComparison.OrdinalIgnoreCase) || name.Equals("default", StringComparison.OrdinalIgnoreCase) || name.Equals("metadata", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict("That name is reserved for the default game pack.");
            }
            // Use the same settings as GetGameConfiguration so tuple fields are kept.
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                IncludeFields = true
            };
            GameConfiguration? gameConfiguration = body.Deserialize<GameConfiguration>(jsonOptions);
            if (gameConfiguration == null)
            {
                return BadRequest("The game pack data is invalid.");
            }
            // Save
            SqlGameConfigurationPersistentStorage storage = new SqlGameConfigurationPersistentStorage(connectionString);
            bool saved = storage.PersistGameConfiguration(gameConfiguration, user.UserName, name, overwrite: false);
            if (!saved)
            {
                return Conflict("You already have a game pack with that name.");
            }
            return Ok();
        }


        /// <summary>
        /// Returns the game packs the signed-in user can choose from: the default pack plus the packs they've saved.
        /// Returns names only, not the full packs.
        /// </summary>
        [HttpGet]
        [Route("configurations")]
        [Produces("application/json")]
        [Authorize]
        public async Task<ActionResult<GameConfigurations[]>> ListGameConfigurations() 
        {
            string connectionString = Configuration["ConnectionString"];
            //get current logged in user
            string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
            if (emailAddress == null)
            {
                return Unauthorized();
            }                
            //looks up users account
            ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
            if (user == null)
            {
                return Unauthorized();
            }               
            //make list of game configs with default game
            List<GameConfigurations> gameConfigurations = new List<GameConfigurations>
            {
                new GameConfigurations { Name = "Cthangband", IsDefault = true }
            };
            //connect to database
            SqlGameConfigurationPersistentStorage storage = new SqlGameConfigurationPersistentStorage(connectionString);
            //get user's saved pack names and add them after the default
            string[] savedNames = storage.GetConfigurationNames(user.UserName);
            foreach (string savedName in savedNames)
            {
                gameConfigurations.Add(new GameConfigurations { Name = savedName, IsDefault = false });
            }
            return Ok(gameConfigurations.ToArray());
        }

        // We are not supporting configurations by ID yet ... just default

        //[HttpGet]
        //[Route("configuration/{guid}")]
        //[Produces("application/json")]
        //public async Task<ActionResult<GameConfiguration>> GetConfiguration(string userId, string guid)
        //{
        //    string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
        //    if (emailAddress == null)
        //        return Unauthorized();

        //    ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
        //    if (user == null)
        //        return Unauthorized();
        //    SavedGameDetails[] updatedSavedGameList = await PersistentStorage.ListAsync(user.Id);

        //    return GameService.GetGameConfiguration(userId, guid);

        //    // Create a new instance of the Sql persistent storage so that concurrent games do not interfere with each other.
        //    ICorePersistentStorage corePersistentStorage = new SqlCorePersistentStorage(ConnectionString, userId, guid);

        //    return GameConfiguration.LoadConfiguration(corePersistentStorage);
        //}

        [HttpGet]
        [Route("configurations/metadata")]
        [Produces("application/json")]
        [AllowAnonymous]
        public ActionResult<(PropertyMetadata[], EnumMetadata[])> GetGameConfigurationMetadata()
        {
            PropertyMetadata[] metadata = GameConfigurationMetadata.Metadata;
            EnumMetadata[] enums = GameConfigurationMetadata.Enums;
            return Ok(new GameMetadata(metadata, enums));
        }
        //#endregion
    }
}
