#!/bin/sh
set -eu

mode=${1:-}

compose() {
    docker compose --env-file .env.production -f docker-compose.production.yml "$@"
}

certificate_exists() {
    compose run --rm --no-deps --entrypoint /bin/sh certbot \
        -c '[ -f /etc/letsencrypt/live/gradivolearn.ch/fullchain.pem ]'
}

deploy_nginx() {
    install -d -m 0755 deploy/nginx/conf.d
    rm -f deploy/nginx/conf.d/gradivo.conf

    if certificate_exists; then
        cp deploy/nginx/templates/gradivo.https.conf deploy/nginx/conf.d/gradivo.conf
    else
        cp deploy/nginx/templates/gradivo.bootstrap.conf deploy/nginx/conf.d/gradivo.conf
    fi

    compose up -d --no-deps --force-recreate nginx

    if ! certificate_exists; then
        compose run --rm --no-deps --entrypoint /bin/sh certbot -c '
            certbot certonly \
                --webroot \
                --webroot-path /var/www/certbot \
                --email "$LETSENCRYPT_EMAIL" \
                --agree-tos \
                --no-eff-email \
                --non-interactive \
                --domains gradivolearn.ch \
                --domains www.gradivolearn.ch'

        cp deploy/nginx/templates/gradivo.https.conf deploy/nginx/conf.d/gradivo.conf
        compose up -d --no-deps --force-recreate nginx
    else
        compose run --rm --no-deps certbot renew --webroot --webroot-path /var/www/certbot
        compose exec -T nginx nginx -s reload
    fi
}

deploy_database() {
    compose up -d postgres
    compose rm -sf schema
    compose up --abort-on-container-exit --exit-code-from schema schema
}

deploy_app() {
    compose pull web
    compose up -d --no-deps web
}

case "$mode" in
    nginx)
        deploy_nginx
        ;;
    app)
        deploy_app
        ;;
    database)
        deploy_database
        ;;
    app-db)
        deploy_database
        deploy_app
        ;;
    *)
        echo "Usage: $0 {nginx|app|database|app-db}" >&2
        exit 2
        ;;
esac
