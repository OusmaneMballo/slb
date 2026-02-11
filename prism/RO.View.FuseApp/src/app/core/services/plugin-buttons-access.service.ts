import { Injectable } from '@angular/core';
import { ButtonAccess, PluginButtons, PluginInfo, RoleType } from '../models';

export interface ButtonAccessManager {
  getButtonsAccess(_pluginInfo: PluginInfo): ButtonAccess;
}
@Injectable({ providedIn: 'root' })
export class PluginButtonAccessService implements ButtonAccessManager {
  public getButtonsAccess(_pluginInfo: PluginInfo): ButtonAccess {
    const buttonAccess: ButtonAccess = {
      hide: this.hideButton(_pluginInfo),
      desable: this.desableButton(),
    };
    return buttonAccess;
  }
  private desableButton(): boolean {
    return false;
  }
  private hideButton(_pluginInfo: PluginInfo): boolean {
    switch (_pluginInfo.pluginButton) {
      case PluginButtons.Save:
        if (_pluginInfo.currentGroup === RoleType.Contributors) {
          return false;
        }

        break;
      case PluginButtons.Delete:
        if (_pluginInfo.currentGroup === RoleType.Contributors) {
          return false;
        }

        break;
      case PluginButtons.SubmitForReview:
        if (
          _pluginInfo.currentGroup === RoleType.Contributors &&
          _pluginInfo.pluginStatus === true
        ) {
          return false;
        }

        break;
      case PluginButtons.RevokeSubmission:
        if (
          _pluginInfo.currentGroup === RoleType.Contributors &&
          _pluginInfo.pluginStatus === true
        ) {
          return false;
        }

        break;
      case PluginButtons.BusinessApproval:
        if (
          _pluginInfo.currentGroup === RoleType.Business &&
          _pluginInfo.pluginStatus === false
        ) {
          return false;
        }

        break;
      case PluginButtons.TechnicalApproval:
        if (
          _pluginInfo.currentGroup === RoleType.Technical &&
          _pluginInfo.pluginStatus === false
        ) {
          return false;
        }

        break;
      case PluginButtons.RevokeBusinessApproval:
        // eslint-disable-next-line no-case-declarations
        const businessApproval = _pluginInfo.approvalType.filter(
          (a) => a.toLowerCase() === 'business',
        );
        if (
          _pluginInfo.currentGroup === RoleType.Business &&
          _pluginInfo.pluginStatus === false &&
          businessApproval.length > 0
        ) {
          return false;
        }

        break;
      case PluginButtons.RevokeTechnicalApproval:
        // eslint-disable-next-line no-case-declarations
        const technicalApproval = _pluginInfo.approvalType.filter(
          (a) => a.toLowerCase() === 'technical',
        );
        if (
          _pluginInfo.currentGroup === RoleType.Technical &&
          _pluginInfo.pluginStatus === false &&
          technicalApproval.length > 0
        ) {
          return false;
        }

        break;
    }

    return true;
  }
}
