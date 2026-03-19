FROM nginx:stable-alpine

# Копируем готовые файлы из CI
COPY ./publish/frontend/ /usr/share/nginx/html

# Копируем конфиг nginx (если есть) - отдельно
COPY ./publish/frontend/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]