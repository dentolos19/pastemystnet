# Publishing

The repository has no release workflow, so the NuGet package is published by hand. The wiki deploys on its own.

## NuGet Package

1. Bump `Version` in [`PasteMystNet.csproj`](../../src/PasteMystNet/PasteMystNet.csproj).
2. Check, build, and test the solution.

   ```sh
   just check
   just test
   ```

3. Pack the library, comparing its public API with the last published version. The project includes [`docs/icon.png`](../icon.png) as the package icon.

   ```sh
   dotnet pack src/PasteMystNet -c Release -o .tmp/packages -p:EnablePackageValidation=true -p:PackageValidationBaselineVersion=<last-version>
   ```

4. Push the package with an API key from your [NuGet account](https://www.nuget.org/account/apikeys).

   ```sh
   dotnet nuget push .tmp/packages/PasteMystNet.<version>.nupkg --api-key <key> --source https://api.nuget.org/v3/index.json
   ```

5. Create a GitHub release for the version, since the wiki sidebar links to the releases page as the changelog.

## Wiki

Edit the pages in [`docs/wiki/`](../wiki/) and push to `main`. The [Wiki Documentation workflow](../../.github/workflows/wiki.yml) replaces the GitHub wiki with the folder's contents. Run it manually from the Actions tab to redeploy without changes.
