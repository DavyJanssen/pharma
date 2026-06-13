-- PostgreSQL datamodel voor AIS-voorraad en traceability.
-- Geïnspireerd op EMVO/NMVS-logica (GS1 + Belgische CNK), genormaliseerd tot 3NF.
--
-- Fresh Docker installs: this full script (docker-entrypoint-initdb.d).
-- Existing databases: run migrations/001_add_producers_deliverers.sql instead.
--
-- Drie niveaus:
--   products     – stamdata (wat is dit medicijn?)
--   batches      – productierun (lot + vervaldatum; gedeeld door 1D en 2D)
--   stock_items  – fysieke voorraad (bulk quantity voor 1D, uniek serienummer per rij voor 2D)

BEGIN;

-- Bestaande objecten verwijderen (uitzetten in productie indien nodig).
DROP TABLE IF EXISTS stock_items CASCADE;
DROP TABLE IF EXISTS product_deliverer_prices CASCADE;
DROP TABLE IF EXISTS batches CASCADE;
DROP TABLE IF EXISTS products CASCADE;
DROP TABLE IF EXISTS deliverers CASCADE;
DROP TABLE IF EXISTS producers CASCADE;
DROP TYPE IF EXISTS stock_item_status CASCADE;

CREATE TYPE stock_item_status AS ENUM (
    'In Stock',
    'Dispensed',
    'Expired',
    'Damaged'
);

-- Fabrikanten / producenten (Kenvue, Sandoz, Viatris, …).
CREATE TABLE producers (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255),
    phone VARCHAR(50),
    website VARCHAR(255),
    address TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT uq_producers_name UNIQUE (name)
);

CREATE INDEX idx_producers_name ON producers (name);

-- Leveranciers / bestelkanalen.
CREATE TABLE deliverers (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255),
    phone VARCHAR(50),
    website VARCHAR(255),
    address TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT uq_deliverers_name UNIQUE (name)
);

CREATE INDEX idx_deliverers_name ON deliverers (name);

-- 1. STAMDATA: het medicijn als catalogus-item.
CREATE TABLE products (
    id BIGSERIAL PRIMARY KEY,
    producer_id BIGINT,
    cnk_code VARCHAR(10) NOT NULL,
    gtin_code VARCHAR(14),
    brand_name VARCHAR(255) NOT NULL,
    dosage VARCHAR(50),
    pack_size INTEGER NOT NULL,
    is_serialized BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT fk_products_producer
        FOREIGN KEY (producer_id) REFERENCES producers (id) ON DELETE SET NULL,
    CONSTRAINT uq_products_cnk_code UNIQUE (cnk_code),
    CONSTRAINT uq_products_gtin_code UNIQUE (gtin_code),
    CONSTRAINT chk_products_pack_size CHECK (pack_size > 0),
    CONSTRAINT chk_products_gtin_format
        CHECK (gtin_code IS NULL OR gtin_code ~ '^[0-9]{8,14}$')
);

CREATE INDEX idx_products_brand_name ON products (brand_name);
CREATE INDEX idx_products_is_serialized ON products (is_serialized);
CREATE INDEX idx_products_producer_id ON products (producer_id);

-- Prijs per verpakking per leverancier (EUR).
CREATE TABLE product_deliverer_prices (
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

CREATE INDEX idx_product_deliverer_prices_product_id
    ON product_deliverer_prices (product_id);
CREATE INDEX idx_product_deliverer_prices_deliverer_id
    ON product_deliverer_prices (deliverer_id);

-- 2. BATCH DATA: de productierun (gedeeld door 1D en 2D).
CREATE TABLE batches (
    id BIGSERIAL PRIMARY KEY,
    product_id BIGINT NOT NULL,
    batch_number VARCHAR(50) NOT NULL,
    expiry_date DATE NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT fk_batches_product
        FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
    CONSTRAINT uq_batches_product_batch_number
        UNIQUE (product_id, batch_number)
);

CREATE INDEX idx_batches_product_id ON batches (product_id);
CREATE INDEX idx_batches_expiry_date ON batches (expiry_date);

-- 3. INVENTORY / ITEM DATA: fysieke voorraad op de plank.
CREATE TABLE stock_items (
    id BIGSERIAL PRIMARY KEY,
    batch_id BIGINT NOT NULL,

    -- 2D (geserialiseerd): uniek serienummer per doosje.
    -- 1D (niet-geserialiseerd): NULL; quantity telt de bulkvoorraad van die batch.
    serial_number VARCHAR(20),
    quantity INTEGER NOT NULL DEFAULT 1,
    status stock_item_status NOT NULL DEFAULT 'In Stock',
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),

    CONSTRAINT fk_stock_items_batch
        FOREIGN KEY (batch_id) REFERENCES batches (id) ON DELETE CASCADE,
    CONSTRAINT chk_stock_items_quantity CHECK (quantity > 0),
    CONSTRAINT chk_stock_items_serial_or_bulk
        CHECK (
            (serial_number IS NOT NULL AND quantity = 1)
            OR (serial_number IS NULL)
        )
);

-- Binnen een batch mag een serienummer maar één keer voorkomen (2D-detectie).
CREATE UNIQUE INDEX uq_stock_items_batch_serial
    ON stock_items (batch_id, serial_number)
    WHERE serial_number IS NOT NULL;

-- Per batch maximaal één bulkrij voor 1D-voorraad (serial_number IS NULL).
CREATE UNIQUE INDEX uq_stock_items_batch_bulk
    ON stock_items (batch_id)
    WHERE serial_number IS NULL;

CREATE INDEX idx_stock_items_batch_id ON stock_items (batch_id);
CREATE INDEX idx_stock_items_status ON stock_items (status);

-- updated_at automatisch bijwerken (PostgreSQL heeft geen ON UPDATE CURRENT_TIMESTAMP).
CREATE OR REPLACE FUNCTION trg_set_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at := now();
    RETURN NEW;
END;
$$;

CREATE TRIGGER stock_items_set_updated_at
    BEFORE UPDATE ON stock_items
    FOR EACH ROW
    EXECUTE PROCEDURE trg_set_updated_at();

CREATE TRIGGER product_deliverer_prices_set_updated_at
    BEFORE UPDATE ON product_deliverer_prices
    FOR EACH ROW
    EXECUTE PROCEDURE trg_set_updated_at();

-- ---------------------------------------------------------------------------
-- Voorbeelddata
-- ---------------------------------------------------------------------------

INSERT INTO producers (name, contact_email, phone, website, address)
VALUES
    (
        'Kenvue',
        'info@kenvue.com',
        '+32 2 123 45 67',
        'https://www.kenvue.com',
        'Turnhoutseweg 30, 2340 Beerse, Belgium'
    ),
    (
        'Sandoz',
        'contact@sandoz.com',
        '+41 61 324 11 11',
        'https://www.sandoz.com',
        'Holzmattstrasse 26, 4058 Basel, Switzerland'
    );

INSERT INTO deliverers (name, contact_email, phone, website, address)
VALUES
    (
        'Alliance Healthcare',
        'orders@alliance-healthcare.be',
        '+32 2 456 78 90',
        'https://www.alliance-healthcare.be',
        'Industrielaan 15, 1070 Anderlecht, Belgium'
    ),
    (
        'Pharma Logistics NV',
        'bestellingen@pharmalogistics.be',
        '+32 3 789 01 23',
        'https://www.pharmalogistics.be',
        'Havenweg 42, 2030 Antwerpen, Belgium'
    );

-- 1D-medicijn (CNK + lot, geen serienummer).
INSERT INTO products (
    producer_id,
    cnk_code,
    gtin_code,
    brand_name,
    dosage,
    pack_size,
    is_serialized
)
VALUES (
    1,
    '1234567',
    NULL,
    'Dafalgan Forte 1g',
    '1000 mg',
    50,
    FALSE
);

-- 2D-medicijn (DataMatrix: GTIN + serial + lot + expiry).
INSERT INTO products (
    producer_id,
    cnk_code,
    gtin_code,
    brand_name,
    dosage,
    pack_size,
    is_serialized
)
VALUES (
    2,
    '4610481',
    '08718951031241',
    'ELMEX ANTI-CARIES PROFESSIONAL TANDPASTA 75 ML',
    '75 ml',
    1,
    TRUE
);

INSERT INTO product_deliverer_prices (product_id, deliverer_id, price_per_pack)
VALUES
    (1, 1, 8.75),
    (1, 2, 9.20);

INSERT INTO batches (product_id, batch_number, expiry_date)
VALUES
    (1, 'LOT-1D-2025-A', '2027-06-30'),
    (2, 'AB12345', '2027-08-31');

-- Scenario A: 1D bulkvoorraad (één rij per batch, quantity = aantal stuks).
INSERT INTO stock_items (batch_id, serial_number, quantity, status)
VALUES (1, NULL, 25, 'In Stock');

-- Scenario B: 2D individuele doosjes (één rij per serienummer).
INSERT INTO stock_items (batch_id, serial_number, quantity, status)
VALUES
    (2, 'X7F92KLA88P', 1, 'In Stock'),
    (2, 'X7F92KLA88Q', 1, 'In Stock');

-- ---------------------------------------------------------------------------
-- Voorbeeldquery: totaal aantal stuks op voorraad per product (1D én 2D).
--
-- SELECT SUM(si.quantity) AS total_in_stock
-- FROM stock_items si
-- JOIN batches b ON b.id = si.batch_id
-- WHERE b.product_id = :product_id
--   AND si.status = 'In Stock';
-- ---------------------------------------------------------------------------

COMMIT;
