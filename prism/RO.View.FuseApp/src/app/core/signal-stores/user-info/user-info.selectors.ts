import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { Toggle, UserInfoState } from './user-info.store';
import { computed } from '@angular/core';
import {
  ADMINS,
  BUSINESS_APPROVERS,
  CONTRIBUTORS,
  DEPLOYMENT_ENGINEERS,
  QUALITY_ASSURANCE,
  READERS,
  RoleType,
  TECHNICAL_APPROVERS,
} from '../../models';

export function withUserInfoSelectors() {
  return signalStoreFeature(
    { state: type<UserInfoState>() },
    withComputed(
      ({
        currentUser,
        users,
        loadingCurrentUser,
        filter,
        currentGroup: current,
      }) => ({
        currentLoggedInUser: computed(() => currentUser()),
        isAdmin: computed(() => {
          if (current() !== undefined) {
            return current().includes(ADMINS);
          }

          return (
            currentUser()?.roles.filter((x) => x.includes(ADMINS)).length > 0
          );
        }),

        isBusinessApprover: computed(() => {
          if (current() !== undefined) {
            return (
              current().includes(BUSINESS_APPROVERS) ||
              current().includes(ADMINS)
            );
          }

          return (
            currentUser()?.roles.filter(
              (x) => x.includes(BUSINESS_APPROVERS) || x.includes(ADMINS),
            ).length > 0
          );
        }),

        isTechnicalApprover: computed(() => {
          if (current() !== undefined) {
            return (
              current().includes(TECHNICAL_APPROVERS) ||
              current().includes(ADMINS)
            );
          }

          return (
            currentUser()?.roles.filter(
              (x) => x.includes(TECHNICAL_APPROVERS) || x.includes(ADMINS),
            ).length > 0
          );
        }),

        isQA: computed(() => {
          if (current() !== undefined) {
            return (
              current().includes(QUALITY_ASSURANCE) ||
              current().includes(ADMINS)
            );
          }

          return (
            currentUser()?.roles.filter(
              (x) => x.includes(QUALITY_ASSURANCE) || x.includes(ADMINS),
            ).length > 0
          );
        }),

        isDeploymentEngineer: computed(() => {
          if (current() !== undefined) {
            return (
              current().includes(DEPLOYMENT_ENGINEERS) ||
              current().includes(ADMINS)
            );
          }

          return (
            currentUser()?.roles.filter(
              (x) => x.includes(DEPLOYMENT_ENGINEERS) || x.includes(ADMINS),
            ).length > 0
          );
        }),

        isReader: computed(() => {
          if (current() !== undefined) {
            return current().includes(READERS);
          }

          return (
            currentUser()?.roles.filter((x) => x.includes(READERS)).length > 0
          );
        }),

        isContributor: computed(() => {
          if (current() !== undefined) {
            return (
              current().includes(CONTRIBUTORS) || current().includes(ADMINS)
            );
          }

          return (
            currentUser()?.roles.filter(
              (x) => x.includes(CONTRIBUTORS) || x.includes(ADMINS),
            ).length > 0
          );
        }),

        filteredUsers: computed(() => {
          const filteredUsers = [];
          let searchStringArray = [];
          if (filter().searchString !== '')
            searchStringArray = filter().searchString.split(' ');
          if (filter().toggleType === Toggle.All) {
            users().forEach((user) => {
              let userFound: boolean = true;
              searchStringArray.forEach((searchString) => {
                userFound =
                  user.displayName
                    ?.toLowerCase()
                    .includes(searchString?.toLowerCase()) ||
                  user.email
                    ?.toLowerCase()
                    .includes(searchString?.toLowerCase());
              });

              if (userFound) filteredUsers.push(user);
            });
          } else {
            const usersByRole = users().filter((user) =>
              // eslint-disable-next-line @typescript-eslint/consistent-type-assertions
              user.roles.includes(filter().toggleType as RoleType),
            );
            usersByRole.forEach((user) => {
              let userFound: boolean = true;
              searchStringArray.forEach((searchString) => {
                userFound =
                  user.displayName
                    ?.toLowerCase()
                    .includes(searchString?.toLowerCase()) ||
                  user.email
                    ?.toLowerCase()
                    .includes(searchString?.toLowerCase());
              });

              if (userFound) filteredUsers.push(user);
            });
          }

          return filteredUsers;
        }),

        isValidUser: computed(() => {
          return loadingCurrentUser()
            ? false
            : currentUser().displayName !== 'Test User' ||
                currentUser().roles?.length === 0;
        }),
      }),
    ),
  );
}
