Support for ASP.NET Core Identity was added to your project.

For setup and configuration information, see https://go.microsoft.com/fwlink/?linkid=2116645.

dotnet publish -c Release -p:UseAppHost=false
Solve this error:Unhandled exception. System.InvalidOperationException: Unable to configure HTTPS endpoint. No server certificate was specified, and the default developer certificate could not be found or is out of date.
Solution:
1. dotnet dev-certs https --clean
2. dotnet dev-certs https --trust
3. Restart VS
