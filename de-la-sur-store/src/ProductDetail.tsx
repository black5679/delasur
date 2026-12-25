import { useState } from "react";
import type { CatalogItem } from "./types/store";
import { productImageSrc } from "./utils/store";

type ProductDetailProps = {
  item: CatalogItem | null;
  loading: boolean;
  related: CatalogItem[];
  onBack: () => void;
  onSelect: (item: CatalogItem) => void;
  onAdd: (item: CatalogItem, quantity: number) => void;
};

const money = (value: number | null, currency = "PEN") => value == null
  ? "Precio a consultar"
  : new Intl.NumberFormat("es-PE", { style: "currency", currency }).format(value);

const ProductDetail = ({ item, loading, related, onBack, onSelect, onAdd }: ProductDetailProps) => {
  const [quantity, setQuantity] = useState(1);

  if (loading) return <section className="detail-status"><span className="spinner" />Cargando la pieza…</section>;
  if (!item) return <section className="detail-status"><div><p className="eyebrow">Colección</p><h1>Pieza no encontrada</h1><p>Esta joya ya no está disponible o el enlace no es válido.</p><button onClick={onBack}>Volver a la colección</button></div></section>;

  const dimensions = [item.length, item.width, item.height].some(value => value > 0)
    ? `${item.length} × ${item.width} × ${item.height} mm`
    : "Consultar medidas";

  return (
    <>
      <section className="product-detail">
        <button className="detail-back" onClick={onBack}>← Volver a la colección</button>
        <div className="detail-gallery">
          <div className="detail-main-image"><img src={productImageSrc(item)} alt={item.name} /><span>De La Sur</span></div>
          <div className="detail-secondary"><div className="detail-monogram">DS</div><img src={productImageSrc(item)} alt={`Detalle de ${item.name}`} /></div>
        </div>
        <div className="detail-info">
          <p className="eyebrow">Colección De La Sur</p>
          <h1>{item.name}</h1>
          <p className="detail-price">{money(item.price, item.currency ?? "PEN")}</p>
          <p className="detail-description">{item.description || "Una pieza creada con atención a cada proporción y acabado, pensada para acompañarte durante muchos años."}</p>
          <dl>
            <div><dt>Disponibilidad</dt><dd><i /> {item.availableQuantity} {item.availableQuantity === 1 ? "pieza" : "piezas"}</dd></div>
            <div><dt>Medidas</dt><dd>{dimensions}</dd></div>
            {item.carat > 0 && <div><dt>Peso de gema</dt><dd>{item.carat} ct</dd></div>}
            <div><dt>Entrega</dt><dd>Coordinación personalizada</dd></div>
          </dl>
          <div className="detail-actions">
            <div className="detail-quantity"><button onClick={() => setQuantity(value => Math.max(1, value - 1))}>−</button><span>{quantity}</span><button onClick={() => setQuantity(value => Math.min(item.availableQuantity, value + 1))}>+</button></div>
            <button className="detail-add" onClick={() => onAdd(item, quantity)} disabled={item.availableQuantity < 1}>Agregar a la bolsa</button>
          </div>
          <div className="detail-note"><span>◇</span><p><b>¿Necesitas ayuda para elegir?</b>Conversa con nosotros para recibir una asesoría personalizada.</p></div>
        </div>
      </section>

      {related.length > 0 && <section className="related-products"><p className="eyebrow">También te puede gustar</p><h2>Otras piezas para descubrir</h2><div>{related.map(product => <button key={product.itemStockId} onClick={() => onSelect(product)}><span><img src={productImageSrc(product)} alt={product.name} /></span><b>{product.name}</b><small>{money(product.price, product.currency ?? "PEN")}</small></button>)}</div></section>}
    </>
  );
};

export default ProductDetail;
