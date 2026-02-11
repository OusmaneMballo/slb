import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  ActionType,
  ApprovalType,
  PluginStatus,
  Plugin,
  RoleType,
  User,
} from 'src/app/core/models';
import { LightStatus } from 'src/app/core/components/status-light/status-light.component';
import { ApprovalStatusComponent } from './approval-status.component';

describe('ApprovalStatusComponent', () => {
  let component: ApprovalStatusComponent;
  let fixture: ComponentFixture<ApprovalStatusComponent>;

  const plugin: Plugin = {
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

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ApprovalStatusComponent],
    });
    fixture = TestBed.createComponent(ApprovalStatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should update approvals when plugin changes', () => {
    component.entity = plugin;
    component.updateApprovals(plugin);

    expect(component.businessApprovals[0].approvalType).toEqual(
      ApprovalType.Business,
    );

    expect(component.businessApprovals[0].action).toEqual(ActionType.Accepted);

    expect(component.technicalApprovals[0].approvalType).toEqual(
      ApprovalType.Technical,
    );

    expect(component.technicalApprovals[0].action).toEqual(ActionType.Rejected);
  });

  it('should return correct status for draft', () => {
    component.entity = { ...plugin, status: PluginStatus.New };
    const status = component.getStatus('draft');

    expect(status).toEqual({
      title: 'Draft',
      status: LightStatus.New,
    });
  });

  it('should return correct status for business', () => {
    const user: User = {
      id: '123',
      displayName: 'test',
      email: 'test@abc.com',
      surname: 'test',
      givenName: 'test',
      roles: [RoleType.Business],
    };
    component.businessApprovals = [
      {
        id: '123',
        user,
        date: Date(),
        comment: '',
        approvalType: ApprovalType.Business,
        action: ActionType.Accepted,
      },
    ];
    component.entity = { ...plugin, submittedBy: user };

    const status = component.getStatus('business');

    expect(status).toEqual({
      title: 'Business Review',
      status: LightStatus.Approved,
    });
  });

  it('should return correct status for technical', () => {
    const user: User = {
      id: '123',
      displayName: 'test',
      email: 'test@abc.com',
      surname: 'test',
      givenName: 'test',
      roles: [RoleType.Technical],
    };
    component.technicalApprovals = [
      {
        id: '123',
        user,
        date: Date(),
        comment: '',
        approvalType: ApprovalType.Technical,
        action: ActionType.Rejected,
      },
    ];
    component.entity = { ...plugin, submittedBy: user };

    const status = component.getStatus('technical');

    expect(status).toEqual({
      title: 'Technical Review',
      status: LightStatus.Rejected,
    });
  });

  it('should return correct status for state', () => {
    component.entity = { ...plugin, status: PluginStatus.Accepted };
    const status = component.getStatus('state');

    expect(status).toEqual({
      title: 'Accepted',
      status: LightStatus.Approved,
    });
  });
});
