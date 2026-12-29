FROM docker.io/library/node:24-bookworm-slim AS build

WORKDIR /app

RUN corepack enable

COPY . .
RUN pnpm install --frozen-lockfile

ARG VITE_API
ENV VITE_API=$VITE_API
RUN pnpm build

FROM docker.io/nginxinc/nginx-unprivileged:1.29-alpine

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 8080

CMD ["nginx", "-g", "daemon off;"]
