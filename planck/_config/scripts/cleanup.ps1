# check if any test files survived
Get-ChildItem .
if (Test-Path TestResults) { Get-ChildItem -Recurse TestResults }
Get-ChildItem ..
if (Test-Path ../TestResults) { Get-ChildItem -Recurse ../TestResults }

# cleanup
if (Test-Path ../TestResults) { del -Recurse ../TestResults }
Get-ChildItem ..

# clean area
git clean -x -ff -d