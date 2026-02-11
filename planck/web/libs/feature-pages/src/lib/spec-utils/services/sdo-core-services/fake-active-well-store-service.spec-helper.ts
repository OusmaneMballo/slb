import { BehaviorSubject } from "rxjs";

import { ActiveWellStoreFacade, ActiveWellModels } from "@sdo/core";

export interface ActiveWellStoreServiceSubjects {
  currentWell$?: BehaviorSubject<ActiveWellModels.ActiveWell>;
  activeWell$?: BehaviorSubject<ActiveWellModels.ActiveWell>;
  isWellActive$?: BehaviorSubject<boolean>;
  activeWellSignal$?: BehaviorSubject<boolean>;
  isWellActivating$?: BehaviorSubject<boolean>;
  activationFailed$?: BehaviorSubject<boolean>;
  isOverlayOpen$?: BehaviorSubject<boolean>;
  isOpen?: boolean;
  refresh?(): void;
  setIsOverlayOpen?(isOpen: boolean): void;
}

export function getFakeActiveWellStoreService(
  subjects: ActiveWellStoreServiceSubjects,
): ActiveWellStoreFacade {
  return {
    currentWell$: subjects.currentWell$
      ? subjects.currentWell$.asObservable()
      : undefined,
    activeWell$: subjects.activeWell$
      ? subjects.activeWell$.asObservable()
      : undefined,
    isWellActive$: subjects.isWellActive$
      ? subjects.isWellActive$.asObservable()
      : undefined,
    activeWellSignal$: subjects.activeWellSignal$
      ? subjects.activeWellSignal$.asObservable()
      : undefined,
    isWellActivating$: subjects.isWellActivating$
      ? subjects.isWellActivating$.asObservable()
      : undefined,
    activationFailed$: subjects.activationFailed$
      ? subjects.activationFailed$.asObservable()
      : undefined,
    isOverlayOpen$: subjects.isOverlayOpen$
      ? subjects.isOverlayOpen$.asObservable()
      : undefined,
    refresh: subjects.refresh,
    setIsOverlayOpen: subjects.setIsOverlayOpen,
  } as ActiveWellStoreFacade;
}
