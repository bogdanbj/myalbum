# myalbum
Stamp album generator

## Deploy

### Windows

``` powershell
cd C:\Git\myalbum\src\MyAlbum

dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -o C:\Temp\MyAlbumDist
```

```powershell
cd C:\Git\myalbum\src\FontManager

dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -o C:\Temp\FontManagerDist
```

### macOS (local)

Use `osx-arm64` for Apple Silicon or change it to `osx-x64` for Intel Macs.

```bash
cd /Users/bajenbo/Git/myalbum/src/MyAlbum

dotnet publish MyAlbum.csproj -c Release -r osx-arm64 --self-contained true \
  -p:PublishSingleFile=true \
  -o MyAlbum/MyAlbumDist

# mkdir -p dist/Templates
# cp -R Templates/. dist/Templates/

# ./MyAlbum/MyAlbumDist/MyAlbum --input Canada6.album
```
