### 1. Automatiseret sikkerhedsscanning

**CodeQL:** CodeQL er konfigureret gennem GitHub Actions i `.github/workflows/codeql.yml` og scanner automatisk projektets C#-, JavaScript/TypeScript-kode samt GitHub Actions-workflows ved push, Pull Requests og ugentligt. Formålet er at identificere potentielle sikkerhedsproblemer i vores egen kildekode. Resultaterne kan ses under GitHub Security → Code scanning.

**sårbarheder i koden**

![alt text](CodeQLScan.png)


**Snyk:** Snyk er konfigureret gennem `.github/workflows/snyk.yml` og scanner projektets NuGet-afhængigheder for kendte sårbarheder. Scanningen udføres med `snyk test --all-projects --severity-threshold=high`. Snyk testede 223 afhængigheder og fandt 5 sårbarheder: 1 Critical og 4 High. Resultaterne viste blandt andet problemer i `System.Data.SqlClient`, `System.Text.Json` og `NuGet.Packaging`. Workflowet fejlede, fordi sårbarhederne overskred den valgte alvorlighedsgrænse.

**sårbarheder i dependencies**

![alt text](SnykScan.png)