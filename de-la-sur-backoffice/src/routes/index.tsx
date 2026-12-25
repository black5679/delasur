import { Navigate, type RouteObject } from "react-router";
import MainLayout from "@/layouts/MainLayout.tsx";
import { lazy } from "react";
import ProtectedRoute from "./ProtectedRoute";

// Auth
const SignIn = lazy(() => import('@/views/sign-in'));

// Dashboards
const Dashboard = lazy(() => import("@/views/dashboard"));

// Error
const NotFound = lazy(() => import('@/views/error/404'));
const InternalServerError = lazy(() => import('@/views/error/500'));

// Users
const Users = lazy(() => import('@/views/users'));
const Suppliers = lazy(() => import('@/views/suppliers'));
const Products = lazy(() => import('@/views/products'));
const Manufacturing = lazy(() => import('@/views/manufacturing'));
const SlotTypes = lazy(() => import('@/views/slot-types'));
const RawMaterials = lazy(() => import('@/views/raw-materials'));
const Complaints = lazy(() => import('@/views/complaints'));
const MasterData = lazy(() => import('@/views/master-data'));

// Inventory
const Vaults = lazy(() => import('@/views/inventory/vaults'));

// Purchasing
const Purchasing = lazy(() => import('@/views/purchasing'));
const PurchaseEditor = lazy(() => import("@/views/purchasing/PurchaseEditor"));
const Receiving = lazy(() => import("@/views/receiving"));
const Sales = lazy(() => import("@/views/sales"));
const Pricing = lazy(() => import("@/views/pricing"));
const Billing = lazy(() => import("@/views/billing"));

const authRoutes: RouteObject[] = [{ path: "/sign-in", element: <SignIn /> }];

const errorRoutes: RouteObject[] = [
    { path: '/not-found', element: <NotFound /> },
    { path: '/internal-server-error', element: <InternalServerError /> }
]

const dashboardRoutes: RouteObject[] = [
  { path: "/dashboard", element: <Dashboard /> },
];

const userRoutes: RouteObject[] = [
    { path: "users", element: <ProtectedRoute requiredRoles={['Admin']}><Users /></ProtectedRoute>},
    { path: "suppliers", element: <Suppliers />}
    ,{ path: "products", element: <Products />}
    ,{ path: "manufacturing", element: <Manufacturing />}
    ,{ path: "slot-types", element: <SlotTypes />}
    ,{ path: "raw-materials", element: <RawMaterials />}
    ,{ path: "complaints", element: <Complaints />}
    ,{ path: "master-data", element: <ProtectedRoute requiredRoles={['Admin']}><MasterData /></ProtectedRoute>}
]

const inventoryRoutes: RouteObject[] = [
    { path: "vaults", element: <Vaults /> }
]

const purchasingRoutes: RouteObject[] = [
    { path: "purchasing", element: <Purchasing/> },
    { path: "purchasing/new", element: <PurchaseEditor/> },
    { path: "purchasing/:purchaseId/edit", element: <PurchaseEditor/> },
    { path: "receiving", element: <Receiving/> }
]

const commercialRoutes: RouteObject[] = [
    { path: "sales", element: <Sales /> },
    { path: "pricing", element: <ProtectedRoute requiredRoles={['Admin']}><Pricing /></ProtectedRoute> },
    { path: "billing", element: <ProtectedRoute requiredRoles={['Admin']}><Billing /></ProtectedRoute> }
]

const allRoutes: RouteObject[] = [
  {
    element: (
      <ProtectedRoute>
        <MainLayout />
      </ProtectedRoute>
    ),
    children: [
      {
        path: "/",
        element: <Navigate to="/dashboard" replace />,
      },
      ...dashboardRoutes,
      ...userRoutes,
      ...inventoryRoutes,
      ...purchasingRoutes,
      ...commercialRoutes
    ],
  },
];

const otherRoutes: RouteObject[] = [...authRoutes, ...errorRoutes];

export const routes: RouteObject[] = [...allRoutes, ...otherRoutes, { path: '*', element: <NotFound /> }];
