import { Approval, Plugin, PluginPack } from '../core/models';

export function arePluginsDifferent(plugin1: Plugin, plugin2: Plugin): boolean {
  if (plugin1 === undefined && plugin2 === undefined) {
    return false;
  }

  if (plugin1 === plugin2) {
    return false;
  }

  if (plugin1.status !== plugin2.status) {
    return true;
  }

  return areApprovalsDifferent(plugin1.approvals, plugin2.approvals);
}

export function arePluginPacksDifferent(
  pack1: PluginPack,
  pack2: PluginPack,
): boolean {
  if (pack1 === undefined && pack2 === undefined) {
    return false;
  }

  if (pack1 === pack2) {
    return false;
  }

  if (pack1.status !== pack2.status) {
    return true;
  }

  return areApprovalsDifferent(pack1.approvals, pack2.approvals);
}

export function areApprovalsDifferent(
  approvals1: Approval[],
  approvals2: Approval[],
): boolean {
  if (approvals1 === undefined && approvals2 === undefined) {
    return false;
  }

  if (approvals1.length !== approvals2.length) {
    return true;
  }

  approvals1.forEach((approval1) => {
    const item = approvals2.find((x) => x.id === approval1.id);
    if (item === undefined) {
      return true;
    }

    if (item !== approval1) {
      return true;
    }
  });
  return false;
}
