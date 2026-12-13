set "ROOT=%~dp0"
set "COMPILER=%ROOT%PaintScript Standard\PaintScript 0.1\CompilerAndRuntime\compiler"
set "OUTPUT=%ROOT%Assets\Resources\Binary\Compilers\PaintScript\p0.1.2.js"

pushd "%COMPILER%"
if errorlevel 1 exit /b 1
call npm run build
set "BUILD_EXIT=%ERRORLEVEL%"
popd
if not "%BUILD_EXIT%"=="0" exit /b %BUILD_EXIT%

copy /Y "%COMPILER%\dist\output.js" "%OUTPUT%"
if errorlevel 1 exit /b %errorlevel%