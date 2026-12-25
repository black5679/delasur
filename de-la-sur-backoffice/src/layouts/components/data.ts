import { type MenuItemType } from '@/types/layout'
import { type IconType } from 'react-icons'
import {
  TbBuildingFactory2,
  TbLogout2,
  TbMessageReport,
  TbPackages,
  TbSettings2,
  TbShoppingCart,
  TbTruckDelivery
} from 'react-icons/tb'
import { LuCircleGauge } from 'react-icons/lu'

type UserDropdownItemType = {
  label?: string
  icon?: IconType
  url?: string
  isDivider?: boolean
  isHeader?: boolean
  class?: string
  action?: 'logout'
}

export const userDropdownItems: UserDropdownItemType[] = [
  { label: 'Cuenta', isHeader: true },
  { label: 'Cerrar sesión', icon: TbLogout2, action: 'logout', class: 'text-danger fw-semibold' },
]

export const menuItems: MenuItemType[] = [
  { key: 'navigation', label: 'Principal', isTitle: true },
  {
    key: 'dashboard',
    label: 'Inicio',
    icon: LuCircleGauge,
    url: '/dashboard',
  },
  { key: 'operations', label: 'Gestión', isTitle: true },
  {
    key: 'commercial',
    label: 'Comercial',
    icon: TbShoppingCart,
    children: [
      { key: 'sales', label: 'Ventas', url: '/sales' },
      { key: 'pricing', label: 'Precios', url: '/pricing', requiredRoles: ['Admin'] },
      { key: 'billing', label: 'Facturación electrónica', url: '/billing', requiredRoles: ['Admin'] },
    ],
  },
  {
    key: 'supply',
    label: 'Abastecimiento',
    icon: TbTruckDelivery,
    children: [
      { key: 'suppliers', label: 'Proveedores', url: '/suppliers' },
      { key: 'purchasing', label: 'Compras', url: '/purchasing' },
      { key: 'receiving', label: 'Entrada de mercadería', url: '/receiving' },
    ],
  },
  {
    key: 'products-inventory',
    label: 'Productos e inventario',
    icon: TbPackages,
    children: [
      { key: 'products', label: 'Productos', url: '/products' },
      { key: 'raw-materials', label: 'Materias primas', url: '/raw-materials' },
      { key: 'vaults', label: 'Bóvedas', url: '/vaults' },
      { key: 'slot-types', label: 'Tipos de espacio', url: '/slot-types' },
    ],
  },
  {
    key: 'production',
    label: 'Producción',
    icon: TbBuildingFactory2,
    children: [{ key: 'manufacturing', label: 'Fabricación', url: '/manufacturing' }],
  },
  {
    key: 'customer-service',
    label: 'Atención al cliente',
    icon: TbMessageReport,
    children: [{ key: 'complaints', label: 'Libro de Reclamaciones', url: '/complaints' }],
  },
  {
    key: 'administration',
    label: 'Administración',
    icon: TbSettings2,
    requiredRoles: ['Admin'],
    children: [
      { key: 'users', label: 'Usuarios', url: '/users', requiredRoles: ['Admin'] },
      { key: 'master-data', label: 'Datos maestros', url: '/master-data', requiredRoles: ['Admin'] },
    ],
  },
]
