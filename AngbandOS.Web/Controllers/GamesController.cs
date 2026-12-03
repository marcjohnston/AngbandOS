using AngbandOS.Core.Interface;
using AngbandOS.Core.Interface.Configuration;
using AngbandOS.Core.Interface.Metadata;
using AngbandOS.PersistentStorage;
using AngbandOS.Web.Interface;
using AngbandOS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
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
        [Route("configurations")]
        [Produces("application/json")]
        [Authorize]
        public async Task<ActionResult<GameConfigurations[]>> GetGameConfigurations()
        {

            string? emailAddress = User?.FindFirst(ClaimTypes.Email)?.Value;
            if (emailAddress == null)
                return Unauthorized();

            ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
            if (user == null)
                return Unauthorized();
           
            List<GameConfigurations> gameConfigurations = new List<GameConfigurations>
            {
                new GameConfigurations { Name = "Cthangband", IsDefault = true }
            };

            // TODO: add user configurations
            return Ok(gameConfigurations.ToArray());
        }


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
