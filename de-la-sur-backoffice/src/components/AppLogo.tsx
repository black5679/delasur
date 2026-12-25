
import {Link} from "react-router";

import brandMark from '@/assets/images/de-la-sur-mark-v2.png'

export const BrandMark = ({ height }: { height: number }) => (
  <img className="de-la-sur-brand-mark" src={brandMark} alt="" height={height} width={height} aria-hidden="true" />
)

export const Brand = ({ height, dark = false }: { height: number; dark?: boolean }) => (
  <span className="de-la-sur-brand d-inline-flex align-items-center gap-1">
    <BrandMark height={height} />
    <span
      className={dark ? "text-dark" : "text-white"}
      style={{ fontFamily: "Georgia, serif", fontSize: Math.max(18, Math.round(height * 0.64)), fontWeight: 700, letterSpacing: "0.1em", lineHeight: 1, whiteSpace: "nowrap" }}>
      DE LA SUR
    </span>
  </span>
)

const AppLogo = ({ height }: { height?: number }) => {
  const logoHeight = height ?? 28

  return (
    <>
      <Link to="/" className="logo-dark" aria-label="De La Sur">
        <Brand height={logoHeight} dark />
      </Link>
      <Link to="/" className="logo-light" aria-label="De La Sur">
        <Brand height={logoHeight} />
      </Link>
    </>
  )
}

export default AppLogo
