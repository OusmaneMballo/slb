# Build
FROM node:18-alpine3.18 AS builder
WORKDIR /usr/build
ARG PRISM_BCP_NPMRC_PWD
ARG PRISM_NPMRC_PWD

COPY . .
RUN npm ci
RUN npm run build


# Run
FROM nginx:1.24.0-alpine-slim

COPY --from=builder /usr/build/nginx.conf /etc/nginx/nginx.conf
COPY --from=builder /usr/build/dist/fuse/browser/ /usr/share/nginx/html/