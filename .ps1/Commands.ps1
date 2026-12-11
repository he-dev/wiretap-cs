
return

dotnet pack ../Wiretap/Wiretap.csproj -c Release

# util: Package to NuGet.

$Version="13.0.0"

dotnet pack ../Wiretap/Wiretap.csproj `
    --configuration Release `
    --output ../.out/packages `
    --property:Version=$Version

# util: Publish to NuGet.

dotnet nuget push artifacts/packages/Wiretap.$Version.nupkg `
    --source https://api.nuget.org/v3/index.json

# note: no "--api-key YOUR_API_KEY" switch because the key is in %APPDATA%\NuGet\NuGet.Config