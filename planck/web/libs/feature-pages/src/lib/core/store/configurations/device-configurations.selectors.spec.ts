import * as Selectors from "./device-configurations.selectors";
import { DeviceConfigurationsState } from "./models";

describe("Datascribe.Core.Store.MappingConfiguration.MappingConfiguraitonSelectors", () => {
  const refState: DeviceConfigurationsState = {
    list: [
      {
        id: "1",
        userName: "user1",
        title: "test mapping config",
        configuration: "configuration1",
        createdAt: new Date(),
      },
    ],
  };

  it("should return the good isLoading value", () => {
    expect(Selectors.getLoadingState(refState)).toBeFalsy();
  });

  it("should return configuration list", () => {
    expect(Selectors.getConfigurationList(refState)).toBeTruthy();
  });
});
