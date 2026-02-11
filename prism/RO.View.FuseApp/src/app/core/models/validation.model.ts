export interface ValidationDetail {
  rule: string;
  result: ValidationResult;
}

export enum ValidationResult {
  Passed,
  Failed,
  Pending,
}
