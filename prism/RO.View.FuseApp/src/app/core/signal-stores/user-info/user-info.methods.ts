import { inject } from '@angular/core';
import { tapResponse } from '@ngrx/component-store';
import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';

import { pipe, switchMap } from 'rxjs';
import { User, RoleType, RequestAccess } from '../../models';
import { NotificationService, UserInfoService } from '../../services';
import { ToggleType, UserInfoState } from './user-info.store';

export function withUserInfoMethods() {
  return signalStoreFeature(
    { state: type<UserInfoState>() },
    withMethods(
      (
        store,
        userService = inject(UserInfoService),
        notificationService = inject(NotificationService),
      ) => ({
        loadUserInfo: rxMethod<void>(
          pipe(
            switchMap(() => {
              patchState(store, { loadingCurrentUser: true });
              return userService.getUserInfo().pipe(
                tapResponse({
                  next: (currentUser) => {
                    currentUser.roles = currentUser.roles?.sort();
                    patchState(store, {
                      currentUser,
                      currentGroup:
                        currentUser.roles?.length > 0
                          ? currentUser.roles[0]
                          : RoleType.Reader,
                    });
                  },
                  error: console.error,
                  finalize: () =>
                    patchState(store, { loadingCurrentUser: false }),
                }),
              );
            }),
          ),
        ),
        getUsers: rxMethod<void>(
          pipe(
            switchMap(() => {
              patchState(store, { loadingUsers: true });
              return userService.getUsers().pipe(
                tapResponse({
                  next: (users) => {
                    patchState(store, { users });
                  },
                  error: console.error,
                  finalize: () => patchState(store, { loadingUsers: false }),
                }),
              );
            }),
          ),
        ),
        addUser: rxMethod<User>(
          pipe(
            switchMap((user: User) => {
              patchState(store, { loadingUsers: true });
              return userService.addUser(user).pipe(
                tapResponse({
                  next: (userResponse) => {
                    /*
                     * notificationService.showSuccessMessage(
                     *   `User ${userResponse.email} added successfully`,
                     *   'User Added',
                     * );
                     */
                    patchState(store, {
                      users: [...store.users(), userResponse],
                      loadingUsers: false,
                    });
                  },
                  error: (response: any) => {
                    console.error(response);
                    notificationService.showErrorMessage(
                      `Failed to add user ${user.email}. ${response.error?.detail}`,
                    );
                  },
                  finalize: () => patchState(store, { loadingUsers: false }),
                }),
              );
            }),
          ),
        ),
        updateUser: rxMethod<User>(
          pipe(
            switchMap((user: User) => {
              patchState(store, { loadingUsers: true });
              return userService.updateUser(user).pipe(
                tapResponse({
                  next: (userResponse) => {
                    /*
                     * notificationService.showSuccessMessage(
                     *   `User ${userResponse.email} updated successfully`,
                     *   'Update User',
                     * );
                     */
                    patchState(store, {
                      users: store
                        .users()
                        // eslint-disable-next-line no-confusing-arrow
                        .map((u) =>
                          u.email === userResponse.email ? userResponse : u,
                        ),
                      loadingUsers: false,
                    });
                  },
                  error: (response: any) => {
                    console.error(response);
                    notificationService.showErrorMessage(
                      `Failed to update user ${user.email}. ${response.error?.detail}`,
                      'Update User',
                    );
                  },
                  finalize: () => patchState(store, { loadingUsers: false }),
                }),
              );
            }),
          ),
        ),
        removeUser: rxMethod<string>(
          pipe(
            switchMap((email: string) => {
              patchState(store, { loadingUsers: true });
              return userService.removeUser(email).pipe(
                tapResponse({
                  next: () => {
                    /*
                     * notificationService.showSuccessMessage(
                     *   `User ${email} removed successfully`,
                     *   'Delete User',
                     * );
                     */
                    patchState(store, {
                      users: store
                        .users()
                        .filter((user) => user.email !== email),
                      loadingUsers: false,
                    });
                  },
                  error: (response: any) => {
                    console.error(response);
                    notificationService.showErrorMessage(
                      `Failed to remove user ${email}. ${response.error?.detail}`,
                      'Delete User',
                    );
                  },
                  finalize: () => patchState(store, { loadingUsers: false }),
                }),
              );
            }),
          ),
        ),
        requestAccess: rxMethod<RequestAccess>(
          switchMap((requestAccess: RequestAccess) => {
            patchState(store, { loadingUsers: true });
            return userService.sendRequestAccess(requestAccess).pipe(
              tapResponse({
                next: () => {
                  notificationService.showSuccessMessage(
                    `Access request sent successfully`,
                    'Access Request',
                  );
                },
                error: console.error,
                finalize: () => patchState(store, { loadingUsers: false }),
              }),
            );
          }),
        ),
        setSearchString(searchString: string): void {
          patchState(store, (state) => ({
            filter: { ...state.filter, searchString },
          }));
        },
        setToggleType(toggleType: ToggleType): void {
          patchState(store, (state) => ({
            filter: { ...state.filter, toggleType },
          }));
        },
        setCurrentGroup(role: RoleType): void {
          patchState(store, { currentGroup: role });
        },
      }),
    ),
  );
}
