# Add Computation to Downhole Library

## Steps

Determine if computation is currently supported in `core-computationprocesses-service` or `acquisition-logmemory-service`, if not it must be migrated from Maxwell

### Migration from `core-computationprocesses-service`

* Review computation configuration, [example](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/core-computationprocesses-service/src/ComputationProcesses.Objects.Library/EnvCorrections/EnvCorrectionsConfigurationBase.cs), to determine input parameters
* Review [ChannelConstants.cs](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/5f6b3c58392570aa27ae7d0f522b3fb52d6ecf10?refName=refs/heads/master&path=/core-computationprocesses-service/src/ComputationProcesses.Objects.Library/ChannelConstants.cs) to determine computation input and out channels

### Migration from `acquisition-logmemory-service`

* Review computation, [example](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/acquisition-logmemory-service/src/Acquisition.LogMemory.Service/RmProcessingEngine/Tools/DnM/Computations/EnvCorrections/SlimpulseEnvCorrectionsComputation.cs&version=GBmaster&line=13&lineEnd=13&lineStartColumn=18&lineEndColumn=52&lineStyle=plain&_a=contents), to determine input parameters
* Review computation factory, [example](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/acquisition-logmemory-service/src/Acquisition.LogMemory.Service/RmProcessingEngine/Tools/DnM/Computations/SlimpulseComputationFactory.cs&version=GBmaster&line=10&lineEnd=10&lineStartColumn=18&lineEndColumn=45&lineStyle=plain&_a=contents), to determine computation input and out channels

### Migration from Maxwell

* Review computation in Maxwell repo to determine inputs and outputs, [example](https://dev.azure.com/slb2-swt/Maxwell/_git/Maxwell_Git?path=/HzApplications/PowerPulse/GammaRay/PowerPulseGR_FMod_RT.cpp)

### Continue for any computation source

* Add computation to downhole library, [example](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/downhole-computations-library/src/DownholeComputations.Library/TeleScope/GammaRayEnvironmentalCorrection.cs&version=GBmaster&line=10&lineEnd=10&lineStartColumn=18&lineEndColumn=49&lineStyle=plain&_a=contents)
* Add input parameters to [WellKnownInputParameters](https://dev.azure.com/slb1-swt/Planck/_git/planck/pullrequest/409382?_a=files) if not previously included
* Add unit tests including tests with expected output data from Maxwell or ConnectBHA, [example](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/ext-telescope-plugin/test/UnitTests/TeleScope.UnitTests/RtComputations/GammaRayEnvironmentalCorrectionTests.cs&version=GBmaster&line=9&lineEnd=9&lineStartColumn=14&lineEndColumn=50&lineStyle=plain&_a=contents)
