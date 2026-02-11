export interface AccountGroup {
  items: Item[];
}

export interface Item {
  billingAccountId: string;
  billingAccountName: string;
  departments: Department[];
  groups: Group[];
}

export interface Department {
  id: string;
  name: string;
  groups?: Group[];
}

export interface Group {
  id: string;
  name: string;
  groupType: string;
}
