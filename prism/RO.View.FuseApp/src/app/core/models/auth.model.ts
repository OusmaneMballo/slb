export interface AuthToken {
  userToken: string;
  maxAge: number;
  ttl: string;
}

export interface EndPoint {
  key: string;
  value: string;
}

export interface Context {
  auth: AuthToken;
  apiEndPoints?: EndPoint[];
}
