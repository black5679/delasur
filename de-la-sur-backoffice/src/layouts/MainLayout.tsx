import VerticalLayout from './VerticalLayout'
import { Outlet } from 'react-router'

const MainLayout = () => {
    return (
        <VerticalLayout><Outlet /></VerticalLayout>
    )
}

export default MainLayout
