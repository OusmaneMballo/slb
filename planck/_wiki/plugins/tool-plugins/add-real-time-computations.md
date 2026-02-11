# Add Real-time Computations

## Steps

* [Add computation to downhole library](add-computation-to-downhole-library.md) if needed
* Add input parameters to [WellKnownInputParameters](https://dev.azure.com/slb1-swt/Planck/_git/planck/pullrequest/409382?_a=files) if needed
* [Add computation to plugin with required inputs and outputs](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/ext-telescope-plugin/src/TeleScope.Plugin/RtComputations/GammaRayEnvironmentalCorrection.cs&version=GBmaster&line=8&lineEnd=38&lineStartColumn=1&lineEndColumn=2&lineStyle=plain&_a=contents)
* Add unit test, [example](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/ext-telescope-plugin/test/UnitTests/TeleScope.UnitTests/RtComputations/GammaRayEnvironmentalCorrectionTests.cs&version=GBmaster&line=9&lineEnd=9&lineStartColumn=14&lineEndColumn=50&lineStyle=plain&_a=contents)
