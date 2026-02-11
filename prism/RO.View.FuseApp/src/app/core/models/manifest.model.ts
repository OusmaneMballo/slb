export interface Manifest {
  schemaVersion: string;
  name: string;
  version: string;
  date: string;
  publisher: string;
  description: string;
  icon: string;
  tags: string[];
  id: string;
  implements: string[];
  features: { [key: string]: Feature };
  entryPoint: string;
  dependencies: {
    services: { [key: string]: Service };
  };
  ui: {};
}

export interface Feature {
  description: string;
  name: string;
  targetApplication: string;
}

export interface Service {
  version: string;
  services: string[];
}
