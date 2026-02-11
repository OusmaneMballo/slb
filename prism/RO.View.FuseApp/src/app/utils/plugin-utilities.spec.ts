import {
  ActionType,
  ApprovalType,
  Plugin,
  PluginStatus,
  RoleType,
} from '../core/models';

import { arePluginsDifferent } from './plugin-utilities';

describe('plugin-utilities', () => {
  const pluginRef: Plugin = {
    id: 'abcd',
    pluginId: 'abc-example-plugin',
    name: 'Example Plugin',
    overview: 'Example plugin',
    status: PluginStatus.New,
    platforms: ['Platform1', 'Platform2'],
    productChampion: 'John Doe',
    projectManager: 'Tom Smith',
    createdDate: '2024-06-26T10:13:04.017Z',
    modifiedDate: '2024-06-26T11:15:28.268Z',
    submittedDate: '2024-06-26T11:15:28.268Z',
    submittedBy: {
      id: 'jdoe@abc.com',
      displayName: 'John Doe',
      surname: 'Doe',
      givenName: 'John',
      email: 'jdoe@abc.com',
      roles: [RoleType.Contributors],
    },
    createdBy: {
      id: 'jdoe@abc.com',
      displayName: 'John Doe',
      surname: 'Doe',
      givenName: 'John',
      email: 'jdoe@abc.com',
      roles: [RoleType.Contributors],
    },
    modifiedBy: {
      id: 'jdoe@abc.com',
      displayName: 'John Doe',
      surname: 'Doe',
      givenName: 'John',
      email: 'jdoe@abc.com',
      roles: [RoleType.Contributors],
    },
    dloId: null,
    approvals: [
      {
        approvalType: ApprovalType.Business,
        action: ActionType.Accepted,
        id: '123',
        date: new Date(),
        user: undefined,
        comment: '',
      },
      {
        approvalType: ApprovalType.Technical,
        action: ActionType.Rejected,
        id: '456',
        date: new Date(),
        user: undefined,
        comment: '',
      },
    ],
    files: [],
    comments: [],
    team: [],
  };

  it('plugins are identical if both undefined', () => {
    const result = arePluginsDifferent(undefined, undefined);

    expect(result).toBeFalsy();
  });

  it('plugins are identical if identical', () => {
    const plugin1 = { ...pluginRef };
    const plugin2 = { ...pluginRef };
    const result = arePluginsDifferent(plugin1, plugin2);

    expect(result).toBeFalsy();
  });

  it('plugins are different if status are different', () => {
    const plugin1 = {
      ...pluginRef,
      status: PluginStatus.Accepted,
    };
    const plugin2 = {
      ...pluginRef,
      status: PluginStatus.Rejected,
    };
    const result = arePluginsDifferent(plugin1, plugin2);

    expect(result).toBeTruthy();
  });

  it('plugins are different if approvals are different', () => {
    const plugin1 = {
      ...pluginRef,
      approvals: [
        {
          approvalType: ApprovalType.Business,
          action: ActionType.Accepted,
          id: '123',
          date: new Date(),
          user: undefined,
          comment: '',
        },
      ],
    };
    const plugin2 = {
      ...pluginRef,
      status: PluginStatus.Rejected,
      approvals: [
        {
          approvalType: ApprovalType.Technical,
          action: ActionType.Rejected,
          id: '456',
          date: new Date(),
          user: undefined,
          comment: '',
        },
      ],
    };
    const result = arePluginsDifferent(plugin1, plugin2);

    expect(result).toBeTruthy();
  });
});
