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

~ works at the start of a path in zsh. If it appears after another character, such as -o=~/..., use $HOME instead. The same applies inside quotes, where ~ isn't expanded.

```bash
cd ~/Users/bajenbo~/Git/myalbum/src/MyAlbum

dotnet publish MyAlbum.csproj -c Release -r osx-arm64 --self-contained true \
  -p:PublishSingleFile=true \
  -o ~/MyAlbum/MyAlbumDist
```

Run it with
```bash
cd ~/MyAlbum/MyAlbumDist
./MyAlbum --input Canada6.album
```
