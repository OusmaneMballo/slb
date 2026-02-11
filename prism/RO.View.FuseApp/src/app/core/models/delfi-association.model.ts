interface Association {
  billingAccountId: string;
  departmentAssociations: DepartmentAssociation[];
  name: string;
}

interface DepartmentAssociation {
  name: string;
  departmentId: string;
}

interface GroupAssociation {
  groupId: string;
  name: string;
  departmentId: string;
}

export { GroupAssociation, DepartmentAssociation, Association };
