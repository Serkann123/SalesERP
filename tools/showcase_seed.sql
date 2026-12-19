-- SalesERP screenshot data. Run once against the local Docker database.
-- All changes are atomic; existing business records are retained.
BEGIN;

DO $seed$
DECLARE
    category_names text[] := ARRAY[
      'Domates','Patates','Soğan','Salatalık','Elma','Muz','Havuç','Yeşil Biber','Limon','Çilek',
      'Marul','Ispanak','Maydanoz','Dereotu','Roka','Kabak','Patlıcan','Brokoli','Karnabahar','Pırasa',
      'Sarımsak','Kırmızı Biber','Turp','Mantar','Bezelye','Fasulye','Kiraz','Vişne','Şeftali','Kayısı',
      'Armut','Portakal','Mandalina','Greyfurt','Nar','Üzüm','Karpuz','Kavun','İncir','Erik',
      'Avokado','Kivi','Ananas','Mango','Yaban Mersini','Ahududu','Böğürtlen','Hurma','Ceviz','Badem'
    ];
    product_names text[] := ARRAY['Antalya Domates','Nevşehir Patates','Amasya Kuru Soğan','Çengelköy Salatalık','Amasya Kırmızı Elma','Anamur Muz','Beypazarı Havuç','Çarliston Yeşil Biber','Mersin Limon','Bursa Çilek'];
    image_names text[] := ARRAY['domates','patates','sogan','salatalik','elma','muz','havuc','yesil-biber','limon','cilek'];
    base_prices numeric[] := ARRAY[42,28,24,38,55,72,32,49,44,95];
    weights integer[] := ARRAY[1,2,3,5,10];
    cities text[] := ARRAY['İstanbul','Ankara','İzmir','Bursa','Antalya','Kocaeli','Eskişehir','Konya','Sakarya','Balıkesir'];
    districts text[] := ARRAY['Kadıköy','Çankaya','Karşıyaka','Nilüfer','Muratpaşa','İzmit','Odunpazarı','Selçuklu','Adapazarı','Altıeylül'];
    shop_names text[] := ARRAY['Bereket Manavı','Yeşil Vadi Market','Günaydın Şarküteri','Mahalle Sofrası','Doğa Gıda','Mavi Fırın','Lezzet Durağı','Çınar Market','Ege Mutfağı','Taze Sepet'];
    suppliers text[] := ARRAY['Antalya Hal Birliği','Kapadokya Tarım','Amasya Üretici Kooperatifi','İstanbul Taze Ürünler','Amasya Meyve Birliği','Anamur Muz Üreticileri','Beypazarı Tarım','Akdeniz Sebze Tedarik','Mersin Narenciye','Bursa Meyve Pazarı'];
    category_ids integer[] := ARRAY[]::integer[];
    product_ids integer[] := ARRAY[]::integer[];
    product_prices numeric[] := ARRAY[]::numeric[];
    customer_ids integer[] := ARRAY[]::integer[];
    entry_ids integer[] := ARRAY[]::integer[];
    actor_id integer;
    current_id integer;
    order_id_new integer;
    invoice_id_new integer;
    product_a integer;
    product_b integer;
    qty_a integer;
    qty_b integer;
    amount_a numeric;
    amount_b numeric;
    order_total numeric;
    tax_value numeric;
    ordered_at timestamptz;
    i integer;
    j integer;
    group_no integer;
    variant_no integer;
BEGIN
    IF EXISTS (SELECT 1 FROM invoices WHERE invoice_number = 'VTR-2026-0001') THEN
        RAISE EXCEPTION 'Showcase data already exists; refusing a duplicate run';
    END IF;

    SELECT min(id) INTO actor_id FROM "AspNetUsers" WHERE status = true;
    IF actor_id IS NULL THEN
        RAISE EXCEPTION 'No active user exists for orders';
    END IF;

    FOR i IN 1..50 LOOP
        INSERT INTO categories (name, description, status)
        VALUES (category_names[i], category_names[i] || ' ürünleri ve tedarik seçenekleri', true)
        ON CONFLICT (name) DO NOTHING;
        SELECT category_id INTO current_id FROM categories WHERE name = category_names[i];
        category_ids := array_append(category_ids, current_id);
    END LOOP;

    FOR i IN 1..50 LOOP
        j := ((i - 1) % 10) + 1;
        INSERT INTO customers (name, phone, address, city, district, customer_type, status)
        VALUES (
          shop_names[j] || ' ' || districts[j] || ' ' || (((i - 1) / 10) + 1)::text || '. Şube',
          '05' || lpad((300000000 + i)::text, 9, '0'),
          (10 + i)::text || '. Sokak No: ' || (2 + (i % 25))::text || ', ' || districts[j],
          cities[j], districts[j],
          CASE WHEN j IN (4,6,7,9) THEN 4 ELSE 1 END,
          true
        ) RETURNING customer_id INTO current_id;
        customer_ids := array_append(customer_ids, current_id);
    END LOOP;

    FOR i IN 1..50 LOOP
        group_no := ((i - 1) / 5) + 1;
        variant_no := ((i - 1) % 5) + 1;
        INSERT INTO products (name, price, image_url, category_id, stock_quantity, description, status)
        VALUES (
          product_names[group_no] || ' ' || weights[variant_no]::text || ' kg',
          base_prices[group_no] * weights[variant_no],
          '/uploads/products/seed/' || image_names[group_no] || '.jpg',
          category_ids[group_no],
          0,
          product_names[group_no] || ', taze seçilmiş ' || weights[variant_no]::text || ' kg satış miktarı.',
          true
        ) RETURNING product_id INTO current_id;
        product_ids := array_append(product_ids, current_id);
        product_prices := array_append(product_prices, base_prices[group_no] * weights[variant_no]);

        INSERT INTO product_entries (product_id, quantity, entry_date, purchase_price, supplier_name, status)
        VALUES (current_id, 120 + (i % 8) * 15, now() - ((65 - i) || ' days')::interval,
                round(base_prices[group_no] * weights[variant_no] * 0.72, 2), suppliers[group_no], true)
        RETURNING product_entry_id INTO j;
        entry_ids := array_append(entry_ids, j);
        UPDATE products SET stock_quantity = 120 + (i % 8) * 15 WHERE product_id = current_id;
        INSERT INTO stock_movements (product_id, movement_type, quantity, date, description, product_entry_id, status)
        VALUES (current_id, 'StockEntry', 120 + (i % 8) * 15,
                now() - ((65 - i) || ' days')::interval, suppliers[group_no] || ' mal kabulü', j, true);
    END LOOP;

    FOR i IN 1..50 LOOP
        product_a := product_ids[i];
        product_b := product_ids[((i + 12) % 50) + 1];
        qty_a := 2 + (i % 5);
        qty_b := 1 + (i % 3);
        amount_a := product_prices[i] * qty_a;
        amount_b := product_prices[((i + 12) % 50) + 1] * qty_b;
        order_total := amount_a + amount_b;
        ordered_at := now() - ((51 - i) || ' days')::interval;

        INSERT INTO orders (customer_id, user_id, order_date, total_amount, order_status, description, delivery_address, status)
        VALUES (customer_ids[i], actor_id, ordered_at, order_total,
                CASE WHEN i <= 32 THEN 'Delivered' WHEN i <= 42 THEN 'Shipped' ELSE 'Confirmed' END,
                'Haftalık taze ürün tedariki',
                (10 + i)::text || '. Sokak No: ' || (2 + (i % 25))::text || ', ' || districts[((i-1)%10)+1] || ', ' || cities[((i-1)%10)+1],
                true)
        RETURNING order_id INTO order_id_new;

        INSERT INTO order_details (order_id, product_id, quantity, unit_price, total_price, status)
        VALUES (order_id_new, product_a, qty_a, product_prices[i], amount_a, true),
               (order_id_new, product_b, qty_b, product_prices[((i + 12) % 50) + 1], amount_b, true);

        UPDATE products SET stock_quantity = stock_quantity - qty_a WHERE product_id = product_a;
        UPDATE products SET stock_quantity = stock_quantity - qty_b WHERE product_id = product_b;
        INSERT INTO stock_movements (product_id, movement_type, quantity, date, description, order_id, status)
        VALUES (product_a, 'Sale', qty_a, ordered_at, 'Sipariş sevkiyatı', order_id_new, true),
               (product_b, 'Sale', qty_b, ordered_at, 'Sipariş sevkiyatı', order_id_new, true);

        tax_value := round(order_total / 6, 2);
        INSERT INTO invoices (order_id, invoice_number, date, total_amount, tax_amount, net_amount, invoice_status, status)
        VALUES (order_id_new, 'VTR-2026-' || lpad(i::text, 4, '0'), ordered_at + interval '1 day',
                order_total, tax_value, order_total - tax_value,
                CASE WHEN i <= 35 THEN 'Paid' ELSE 'Pending' END, true)
        RETURNING invoice_id INTO invoice_id_new;

        INSERT INTO payments (invoice_id, payment_date, amount, payment_type, description, status)
        VALUES (invoice_id_new, ordered_at + interval '7 days',
                CASE WHEN i <= 35 THEN order_total ELSE round(order_total / 2, 2) END,
                CASE WHEN i % 3 = 0 THEN 'Banka Transferi' WHEN i % 3 = 1 THEN 'Kredi Kartı' ELSE 'Nakit' END,
                'Fatura tahsilatı', true);
        INSERT INTO installments (invoice_id, installment_number, amount, due_date, is_paid, status)
        VALUES (invoice_id_new, 1, order_total, ordered_at + interval '30 days', i <= 35, true);
    END LOOP;
END
$seed$;

COMMIT;
