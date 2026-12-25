type Props = { onHome: () => void; onComplaints: () => void };

export default function StoreFooter({ onHome, onComplaints }: Props) {
  return <footer>
    <a href="/" className="brand light" onClick={event => { event.preventDefault(); onHome(); }}><span>DE LA SUR</span><small>JOYERÍA</small></a>
    <p>Joyas creadas para acompañar historias reales.</p>
    <div><a href="#coleccion">Colección</a><a href="#historia">Nosotros</a><a href="#servicios">Contacto</a><button type="button" onClick={onComplaints}>Libro de Reclamaciones</button></div>
    <small>© 2026 De La Sur. Todos los derechos reservados.</small>
  </footer>;
}
