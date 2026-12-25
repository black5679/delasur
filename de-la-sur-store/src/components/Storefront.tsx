import type { CatalogItem, CatalogType, Category } from "../types/store";
import { categories, categoryOf, money, productImageSrc } from "../utils/store";

type Props = {
  catalogType: CatalogType;
  category: Category;
  query: string;
  items: CatalogItem[];
  loading: boolean;
  error: boolean;
  onCatalogTypeChange: (type: CatalogType) => void;
  onCategoryChange: (category: Category) => void;
  onQueryChange: (query: string) => void;
  onProductOpen: (item: CatalogItem) => void;
  onAdd: (item: CatalogItem) => void;
};

export default function Storefront({ catalogType, category, query, items, loading, error, onCatalogTypeChange, onCategoryChange, onQueryChange, onProductOpen, onAdd }: Props) {
  return <>
    <section className="hero" id="inicio">
      <img src="/hero-jewelry.png" alt="Anillo de oro con gema central" />
      <div className="hero-copy"><p className="eyebrow">Hecho para permanecer</p><h1>Una joya,<br /><em>tu historia.</em></h1><p>Diseños que celebran lo auténtico, creados con detalle para acompañarte toda la vida.</p><a className="primary-link" href="#coleccion">Descubrir la colección <span>→</span></a></div>
      <span className="hero-index">01 / 03</span>
    </section>
    <section className="promise-strip" aria-label="Nuestros beneficios">
      <div><i>◇</i><span><b>Selección cuidadosa</b>Materiales de alta calidad</span></div>
      <div><i>✦</i><span><b>Hecho con intención</b>Detalles que cuentan historias</span></div>
      <div><i>↗</i><span><b>Atención personal</b>Te acompañamos a elegir</span></div>
    </section>
    <section className="collection" id="coleccion">
      <div className="section-heading"><div><p className="eyebrow">Nuestra selección</p><h2>{catalogType === "product" ? "Joyas para cada momento" : "Gemas sueltas excepcionales"}</h2></div><label className="search"><span>⌕</span><input value={query} onChange={event => onQueryChange(event.target.value)} placeholder={catalogType === "product" ? "Buscar una joya" : "Buscar una gema"} /></label></div>
      <div className="catalog-selector" aria-label="Seleccionar catálogo">
        <button className={catalogType === "product" ? "active" : ""} onClick={() => onCatalogTypeChange("product")}>Joyería</button>
        <button className={catalogType === "gem" ? "active" : ""} onClick={() => onCatalogTypeChange("gem")}>Gemas sueltas</button>
      </div>
      {catalogType === "product" && <div className="category-tabs">{categories.map(item => <button key={item} className={category === item ? "active" : ""} onClick={() => onCategoryChange(item)}>{item}</button>)}</div>}
      {loading && <div className="status-panel"><span className="spinner" />Preparando la colección…</div>}
      {error && <div className="status-panel error">No pudimos cargar la colección. Intenta nuevamente en unos minutos.</div>}
      {!loading && !error && items.length === 0 && <div className="status-panel">Aún no hay joyas disponibles en esta categoría.</div>}
      <div className="product-grid">{items.map((item, index) => <article className="product-card" key={item.itemStockId}>
        <div className={`product-image crop-${index % 3}`} role="button" tabIndex={0} onClick={() => onProductOpen(item)} onKeyDown={event => { if (event.key === "Enter") onProductOpen(item); }}>
          <img src={productImageSrc(item)} alt={item.name} />{index < 2 && <span className="new-tag">Nuevo</span>}
          <button className="quick-add" onClick={event => { event.stopPropagation(); onAdd(item); }} disabled={item.availableQuantity < 1}>Agregar a la bolsa</button>
        </div>
        <div className="product-info"><div><p>{item.catalogType === "gem" ? "Gema suelta" : categoryOf(item.name)}</p><h3>{item.name}</h3></div><strong>{money(item.price, item.currency ?? "PEN")}</strong></div>
        {item.carat > 0 && <small>{item.carat} ct · Disponible</small>}
      </article>)}</div>
    </section>
    <section className="story" id="historia"><div className="story-visual"><span>DS</span></div><div className="story-copy"><p className="eyebrow">Desde el sur, con propósito</p><h2>El lujo está<br />en el significado.</h2><p>Cada pieza nace de una búsqueda paciente: proporciones equilibradas, materiales nobles y acabados que se sienten tan bien como se ven.</p><a href="#servicios">Conoce nuestro proceso →</a></div></section>
    <section className="services" id="servicios"><p className="eyebrow">A tu medida</p><h2>Te acompañamos a encontrarla</h2><div className="service-grid"><div><b>01</b><h3>Asesoría personal</h3><p>Una conversación para entender qué buscas y ayudarte a elegir con confianza.</p></div><div><b>02</b><h3>Diseños especiales</h3><p>Personalizamos materiales y detalles para crear una pieza verdaderamente tuya.</p></div><div><b>03</b><h3>Cuidado de tus joyas</h3><p>Limpieza, revisión y recomendaciones para conservar su belleza por muchos años.</p></div></div></section>
  </>;
}
