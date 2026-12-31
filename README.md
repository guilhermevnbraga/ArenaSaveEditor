# ArenaSaveEditor

<div>
    <img alt="GitHub commit activity" src="https://img.shields.io/github/commit-activity/t/guilhermevnbraga/ArenaSaveEditor">
    <img alt="Último commit" src="https://img.shields.io/github/last-commit/guilhermevnbraga/ArenaSaveEditor">
    <img alt="Tamanho do repositório" src="https://img.shields.io/github/repo-size/guilhermevnbraga/ArenaSaveEditor">
    <img alt="Github contributors" src="https://img.shields.io/github/contributors/guilhermevnbraga/ArenaSaveEditor">
    <img alt="GitHub top language" src="https://img.shields.io/github/languages/top/guilhermevnbraga/ArenaSaveEditor">
    <img alt="License" src="https://img.shields.io/github/license/guilhermevnbraga/ArenaSaveEditor">
</div>

## Sobre

O **ArenaSaveEditor** é um editor de saves para o jogo The Elder Scrolls: Arena (1994), desenvolvido em C# com .NET 8 e WPF. Ele lê e grava os arquivos `SAVEENGN.NN` e `AUTOMAP.NN` diretamente, sem a necessidade de um editor hexadecimal.

É um projeto de fã, sem relação com a Bethesda Softworks ou a ZeniMax Media.

## Funcionalidades

- **Itens no chão:** abre um `SAVEENGN.NN`, lista os itens encontrados e permite editar tipo de arma, material, condição atual e máxima. O valor em ouro e o offset no arquivo aparecem para consulta.
- **Mapa da masmorra:** abre um `AUTOMAP.NN` e revela todos os andares já visitados.
- **Backup automático:** antes de cada gravação é criada uma cópia `.bak` com data e hora.
- **Gravação no mesmo lugar:** o tamanho do arquivo nunca muda, e os bytes ainda não mapeados são preservados.
- **Validação:** a condição atual nunca ultrapassa a máxima.

As abas de personagem e inventário ainda estão desabilitadas.

## Tecnologias Utilizadas

- C# e .NET 8
- WPF
- CommunityToolkit.Mvvm

## Como Executar o Projeto localmente

### Pré-requisitos

- Windows 10 ou 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Passos

```bash
git clone https://github.com/guilhermevnbraga/ArenaSaveEditor.git
cd ArenaSaveEditor
dotnet run
```

Também é possível abrir o `ArenaSaveEditor.slnx` no Visual Studio 2022 e executar com F5.

Na aba de itens, clique em **Open Save (SAVEENGN.NN)**, escolha o arquivo, selecione um item, edite os campos e clique em **Save Changes**. Na aba do mapa, abra o `AUTOMAP.NN`, use **Reveal All Map** e depois **Save Map File**.

## Estrutura

- `Models`: estruturas binárias e enums do formato do save
- `ViewModels`: estado e lógica de apresentação (MVVM)
- `Views`: telas em XAML
- `Services`: leitura e gravação de arquivos, backup e diálogos
- `Converters`: conversores de valor usados nas telas

## Agradecimentos

- [OpenTESArena](https://github.com/afritz1/OpenTESArena), reimplementação open source do motor do Arena
- [UESP](https://en.uesp.net/wiki/Arena:Arena), dados de armas, armaduras e materiais
