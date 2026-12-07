# Ambiente de desenvolvimento

O projeto usa o SDK .NET 10, Git, GitHub CLI e NuGet. No Codex Cloud, mantenha o checkout e a instalação do SDK em diretórios separados. O exemplo usa `/workspace/AgentLab` para o checkout, `/workspace/.dotnet` para o SDK e `/workspace/.dotnet-state` para dados e caches.

## Instalação do SDK .NET 10

A versão validada no executor Linux x64 foi a `10.0.404`. A instalação abaixo requer Bash, `curl`, `jq`, `sha512sum` e `tar`. Execute o bloco em Bash. Ele baixa o SDK e o SHA-512 do catálogo oficial da Microsoft e extrai o pacote somente após validar a integridade.

```bash
(
  set -euo pipefail
  sdk_version=10.0.404
  sdk_dir=/workspace/.dotnet
  sdk_archive=$(mktemp /tmp/agentlab-dotnet-sdk.XXXXXX)
  trap 'rm -f "$sdk_archive"' EXIT

  sdk_metadata=$(curl -fsSL --retry 2 \
    https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json)
  sdk_file=$(jq -er --arg version "$sdk_version" '
    [.releases[].sdks[]? | select(.version == $version) | .files[]
     | select(.rid == "linux-x64" and (.name | endswith(".tar.gz")))]
    | first | [.url, .hash] | @tsv
  ' <<< "$sdk_metadata")
  read -r sdk_url sdk_hash <<< "$sdk_file"

  curl -fsSL --retry 2 "$sdk_url" -o "$sdk_archive"
  printf '%s  %s\n' "$sdk_hash" "$sdk_archive" | sha512sum -c -
  install -d -m 700 "$sdk_dir"
  tar -xzf "$sdk_archive" -C "$sdk_dir"
  "$sdk_dir/dotnet" --list-sdks
)
```

## Variáveis de ambiente e correção do NuGet

Execute este bloco na sessão que fará as verificações. O processo que executa `dotnet` precisa herdar as variáveis.

```bash
export DOTNET_ROOT=/workspace/.dotnet
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_HOME=/workspace/.dotnet-state/cli
export XDG_DATA_HOME=/workspace/.dotnet-state/data
export NUGET_PACKAGES=/workspace/.dotnet-state/packages
install -d -m 700 "$DOTNET_CLI_HOME" "$XDG_DATA_HOME" "$NUGET_PACKAGES"

export XDG_RUNTIME_DIR
XDG_RUNTIME_DIR=$(mktemp -d /tmp/agentlab-runtime.XXXXXX)
chmod 700 "$XDG_RUNTIME_DIR"

dotnet --info
dotnet nuget list source
```

Na validação do ambiente, o rastreamento de sistema mostrou que o runtime tentou criar `/home/agent/.dotnet` para inicializar o mutex `NuGet-Migrations`. O sandbox retornou `EROFS` porque esse caminho estava em um sistema de arquivos somente leitura. Um `XDG_RUNTIME_DIR` gravável, de propriedade do usuário e com permissão `0700` resolveu a falha. A configuração preserva as restrições do sandbox e a verificação TLS.

## Setup reutilizável no Codex Cloud

1. Configure um ambiente reutilizável com acesso ao repositório `rodrigojolivi/Olivitec.AgentLab`. Disponibilize um checkout gravável para o usuário da tarefa. Para usar o caminho dos exemplos, clone com `git clone https://github.com/rodrigojolivi/Olivitec.AgentLab.git /workspace/AgentLab`. Se o checkout já estiver em outra pasta, ajuste `repo_dir` no bloco de validação.
2. Provisione o SDK fora do checkout com o procedimento de instalação. No início de cada instância, aplique o bloco de variáveis e crie um diretório privado para `XDG_RUNTIME_DIR`. Propague as variáveis ao processo da tarefa.
3. Disponibilize acesso HTTPS ao GitHub, ao catálogo e ao endereço de download do SDK da Microsoft e ao NuGet. Use a conexão do GitHub gerenciada pelo Codex para autenticar o acesso ao repositório.
4. Publique a configuração e abra uma nova sessão a partir dela para executar a validação abaixo.

A instalação do SDK e a correção do mutex foram verificadas no executor usado pelo projeto. A publicação de uma configuração persistente e sua validação em uma nova sessão estão pendentes.

## Validação em uma nova sessão

Com as variáveis de ambiente carregadas, confira Git, GitHub CLI, checkout e SDK.

```bash
(
  set -euo pipefail
  repo_dir=/workspace/AgentLab
  git --version
  gh --version
  gh auth status
  git -C "$repo_dir" ls-remote --symref origin HEAD
  git -C "$repo_dir" status --short --branch
  git_dir=$(git -C "$repo_dir" rev-parse --absolute-git-dir)
  test -w "$repo_dir"
  test -w "$git_dir"
  dotnet --info
  dotnet nuget list source
)
```

Restaure um pacote real com cache inicial vazio. O teste usa somente um projeto temporário fora do repositório e remove os arquivos de teste ao terminar.

```bash
(
  set -euo pipefail
  smoke_dir=$(mktemp -d /tmp/agentlab-restore.XXXXXX)
  trap 'rm -rf -- "$smoke_dir"' EXIT
  export NUGET_PACKAGES="$smoke_dir/packages"

  cat > "$smoke_dir/RestoreCheck.csproj" <<'PROJECT'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Newtonsoft.Json" Version="13.0.4" />
  </ItemGroup>
</Project>
PROJECT

  dotnet restore "$smoke_dir/RestoreCheck.csproj" --no-http-cache \
    --source https://api.nuget.org/v3/index.json
  test -f "$NUGET_PACKAGES/newtonsoft.json/13.0.4/newtonsoft.json.13.0.4.nupkg"
  jq -e '.libraries["Newtonsoft.Json/13.0.4"]' \
    "$smoke_dir/obj/project.assets.json" >/dev/null
)
```

A validação anterior restaurou esse pacote com sucesso. Em uma nova sessão, registre a versão retornada por `dotnet --info` e o resultado do restore para confirmar a configuração publicada.
