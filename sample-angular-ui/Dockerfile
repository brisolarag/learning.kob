FROM node:lts-alpine AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm install

COPY . .
RUN npm run build -- --output-path=./dist/out --configuration=production

# ---

FROM nginx:alpine AS final

COPY --from=build /app/dist/out /usr/share/nginx/html

EXPOSE 80