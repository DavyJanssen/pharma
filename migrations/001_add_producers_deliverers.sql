-- Additive migration for existing databases.
-- Safe to run once on a database created from the original schema (without producers/deliverers).

BEGIN;

CREATE TABLE IF NOT EXISTS producers (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255),
    phone VARCHAR(50),
    website VARCHAR(255),
    address TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT uq_producers_name UNIQUE (name)
);

CREATE INDEX IF NOT EXISTS idx_producers_name ON producers (name);

CREATE TABLE IF NOT EXISTS deliverers (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255),
    phone VARCHAR(50),
    website VARCHAR(255),
    address TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT uq_deliverers_name UNIQUE (name)
);

CREATE INDEX IF NOT EXISTS idx_deliverers_name ON deliverers (name);

ALTER TABLE products
    ADD COLUMN IF NOT EXISTS producer_id BIGINT;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'fk_products_producer'
    ) THEN
        ALTER TABLE products
            ADD CONSTRAINT fk_products_producer
            FOREIGN KEY (producer_id) REFERENCES producers (id) ON DELETE SET NULL;
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS idx_products_producer_id ON products (producer_id);

CREATE TABLE IF NOT EXISTS product_deliverer_prices (
    id BIGSERIAL PRIMARY KEY,
    product_id BIGINT NOT NULL,
    deliverer_id BIGINT NOT NULL,
    price_per_pack NUMERIC(10, 2) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT fk_product_deliverer_prices_product
        FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
    CONSTRAINT fk_product_deliverer_prices_deliverer
        FOREIGN KEY (deliverer_id) REFERENCES deliverers (id) ON DELETE CASCADE,
    CONSTRAINT uq_product_deliverer_prices_product_deliverer
        UNIQUE (product_id, deliverer_id),
    CONSTRAINT chk_product_deliverer_prices_price
        CHECK (price_per_pack > 0)
);

CREATE INDEX IF NOT EXISTS idx_product_deliverer_prices_product_id
    ON product_deliverer_prices (product_id);
CREATE INDEX IF NOT EXISTS idx_product_deliverer_prices_deliverer_id
    ON product_deliverer_prices (deliverer_id);

CREATE OR REPLACE FUNCTION trg_set_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at := now();
    RETURN NEW;
END;
$$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger WHERE tgname = 'product_deliverer_prices_set_updated_at'
    ) THEN
        CREATE TRIGGER product_deliverer_prices_set_updated_at
            BEFORE UPDATE ON product_deliverer_prices
            FOR EACH ROW
            EXECUTE PROCEDURE trg_set_updated_at();
    END IF;
END $$;

COMMIT;
