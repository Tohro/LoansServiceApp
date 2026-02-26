FROM nginx:stable-alpine

# Копируем готовые файлы ИЗ CI (не собираем!)
COPY ./publish/frontend/ /usr/share/nginx/html

# Копируем конфиг nginx (если есть)
COPY ./publish/frontend/nginx.conf /etc/nginx/conf.d/default.conf 2>/dev/null || true

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]