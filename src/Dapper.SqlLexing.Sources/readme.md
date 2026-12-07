# Dapper.SqlLexing.Sources

The SQL lexer used by [Dapper.AOT](https://aot.dapperlib.dev/) and Dapper, shipped as source.

Referencing this package compiles a handful of `internal` types into your assembly; it adds no
assembly and no runtime dependency. It is a development dependency, so it does not flow to your
own consumers.

```xml
<PackageReference Include="Dapper.SqlLexing.Sources" Version="..." PrivateAssets="all" />
```

It is an implementation detail of the Dapper libraries, with no compatibility promise between
versions; other projects are welcome to look, but should copy rather than reference it.
