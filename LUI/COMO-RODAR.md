# Como rodar o LUI (API + Angular)

Esta pasta tem os DOIS projetos:

- `LUI.API/`  → a API (.NET 10 + MySQL). Abre no Visual Studio pelo `LUI.sln`.
- `front/`    → o Angular. Abre no VS Code (pasta `front`).

## 1) API

1. Ligue o MySQL (serviço `MySQL80`).
2. Em `LUI.API/appsettings.Development.json`, troque `TROQUE_PELA_SUA_SENHA` pela senha do `root`.
3. No PowerShell, dentro da pasta `LUI.API`:

   ```powershell
   dotnet ef migrations add Inicial
   dotnet ef database update
   dotnet run --launch-profile https
   ```

   (Se faltar o comando `dotnet ef`: `dotnet tool install --global dotnet-ef`.)
   Pelo Visual Studio: Console do Gerenciador de Pacotes → `Add-Migration Inicial`, `Update-Database`, e F5 com o perfil **https**.
4. O terminal mostra `Now listening on: https://localhost:XXXXX`. Abra `https://localhost:XXXXX/swagger`.
   Login: `admin` / `Admin@12345`.
   Se der erro, ele aparece escrito no próprio terminal.

## 2) Angular

Em `front/proxy.conf.json`, confira que a porta do `target` é a mesma do passo 1.

```powershell
cd front
npm install
npm start
```

Abra http://localhost:4200 (só depois de aparecer "Local: http://localhost:4200/" no terminal).
O Angular fala com a API pelo proxy (`front/proxy.conf.json`, porta 58474).
