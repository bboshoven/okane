{ pkgs, ... }:
{
  packages = [ pkgs.git pkgs.coreutils pkgs.podman ];
  languages.dotnet = {
    enable = true;
    package = pkgs.dotnetCorePackages.sdk_10_0;
    lsp.enable = true;
  };
  languages.javascript = {
    enable = true;
    package = pkgs.nodejs_24;
    pnpm.enable = true;
  };

  services.postgres = {
    enable = true;
    listen_addresses = "127.0.0.1";
    initialDatabases = [{ name = "money"; user = "dev"; pass = "dev"; }];
  };

  processes.backend = {
    after = [ "devenv:processes:postgres" ];
    exec = ''
      export ConnectionStrings__MoneySql="''${ConnectionStrings__MoneySql:-Host=127.0.0.1;Database=money;Username=dev;Password=dev}"
      export JwtSettings__SecretKey="''${JwtSettings__SecretKey:-$(${pkgs.openssl}/bin/openssl rand -hex 64)}"
      exec dotnet run --project backend/MoneyBackend --launch-profile MoneyBackend
    '';
  };
  processes.frontend.exec = ''
    cd frontend
    pnpm install --frozen-lockfile && exec pnpm dev
  '';
}
