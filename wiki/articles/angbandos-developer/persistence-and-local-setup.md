# Persistence and Local Setup

The reviewed Web host registers the SQL adapter and configures SQL Server. The repository also contains a MySQL adapter and filesystem components; their presence does not establish that either is a drop-in replacement for all Web account, game, or replay storage.

## Prepare a disposable database

Build the SQL schema project with matching SSDT tooling and check its actual target before choosing a server. Use a disposable local or QA database. Keep schema-deployment privileges separate from the app’s runtime account, and inspect the deployment plan and destination before applying it. Do not copy broad permissions from the archived slides as a production recipe.

## Keep environment details out of source control

Supply the connection setting securely for the environment. Do not commit credentials, token-signing material, private hosts, or example account data from the slides. Use placeholders for documentation. The reviewed Web project targets .NET 6; check the client’s build instructions separately. Historical setup screenshots and commands are not guaranteed bootstrap steps for the current branch.

## Prove the active adapter works

With a disposable account and test database, apply the schema, start the application, sign in, create and resume a small test save, and verify that the data belongs to the fixture account. Check the failing operation before broadening permissions. To evaluate another adapter, document the interfaces it implements, which host registers it, and which workflows it does not yet cover. Some MySQL methods are incomplete, and the filesystem examples have a narrower scope than a full Web deployment.

## Sources and verification

- SourceCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`.
- VerifiedCommitSha: `c6924e3a2821fca2b2cac20170fc05bda714a844`. Source review; no new runtime test.
- [Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=4621&preview=true).
- [Generate SQL Database.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Generate%20SQL%20Database.pptx)
- [Persistence Provider Setup.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Persistence%20Provider%20Setup.pptx)
- [Object Property Design and Binding.pptx](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/Documents/Object%20Property%20Design%20and%20Binding.pptx)
- [AngbandOS.PersistentStorage.Sql.Schema.sqlproj](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.PersistentStorage.Sql.Schema/AngbandOS.PersistentStorage.Sql.Schema.sqlproj)
- [Program.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/Program.cs)
- [AngbandOS.Web.csproj](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/AngbandOS.Web.csproj)
- [README.md](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.Web/ClientApp/README.md)
- [SqlWebPersistentStorage.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.SqlPersistentStorage/SqlWebPersistentStorage.cs)
- [MySqlWebPersistentStorage.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.PersistentStorage.MySql/MySqlWebPersistentStorage.cs)
- [FileSystemGameConfigurationPersistentStorage.cs](https://github.com/marcjohnston/AngbandOS/blob/c6924e3a2821fca2b2cac20170fc05bda714a844/AngbandOS.PersistentStorage.FileSystem/FileSystemGameConfigurationPersistentStorage.cs)
