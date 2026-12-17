# .NET AI Engineering Toolkit

Deterministic retrieval and quote checks for C# RAG applications, with no hosted model required.

**[Read the walkthrough](walkthrough.md)** · [Najeeb Ullah](https://devhub.loadlinkerhub.com/author/najeeb-ullah) · MIT

## Run locally

From the repository root, use the .NET 10 SDK. The first restore uses NuGet. No credentials are required.

```sh
dotnet test tests/Tests.csproj -c Release
dotnet run --project src -c Release -- refunds take
```

## How it works

```mermaid
flowchart TD
    Question --> Tokens[Distinct terms]
    Tokens --> Rank[Page overlap score]
    Rank --> Evidence[Top matching pages]
    Evidence --> Check[Document and page and quote check]
    Claim[Proposed citation] --> Check
```

Start with [the implementation](src/Program.cs) and [the regression tests](tests/). This teaching project uses synthetic data. The walkthrough covers what to change before using the pattern in a deployed system.

## Contribute

Include a failing test or minimal reproduction, the SDK version and the expected result. Keep sample inputs synthetic.
