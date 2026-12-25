import { userDropdownItems } from '@/layouts/components/data'

import {Link} from "react-router";
import { Fragment } from 'react'
import { Dropdown, DropdownDivider, DropdownItem, DropdownMenu, DropdownToggle } from 'react-bootstrap'
import { TbChevronDown } from 'react-icons/tb'

import { useAuthContext } from '@/context/useAuthContext'
import { userFullName, userInitials } from '@/helpers/user-display'

const UserProfile = () => {
  const { removeSession, user } = useAuthContext()
  return (
    <div className="topbar-item nav-user">
      <Dropdown align="end">
        <DropdownToggle as={'a'} className="topbar-link dropdown-toggle drop-arrow-none px-2">
          <span className="rounded-circle me-lg-2 d-flex align-items-center justify-content-center bg-primary text-white fw-semibold" style={{ width: 32, height: 32 }} aria-hidden="true">{userInitials(user)}</span>
          <div className="d-lg-flex align-items-center gap-1 d-none">
            <h5 className="my-0">{userFullName(user)}</h5>
            <TbChevronDown className="align-middle" />
          </div>
        </DropdownToggle>
        <DropdownMenu className="dropdown-menu-end">
          {userDropdownItems.map((item, idx) => (
            <Fragment key={idx}>
              {item.isHeader ? (
                <div className="dropdown-header noti-title">
                  <h6 className="text-overflow m-0">{item.label}</h6>
                </div>
              ) : item.isDivider ? (
                <DropdownDivider />
              ) : item.action === 'logout' ? (
                <DropdownItem as="button" className={item.class} onClick={removeSession}>
                  {item.icon && <item.icon className="me-2 fs-17 align-middle" />}
                  <span className="align-middle">{item.label}</span>
                </DropdownItem>
              ) : (
                <DropdownItem as={Link} to={item.url ?? ''} className={item.class}>
                  {item.icon && <item.icon className="me-2 fs-17 align-middle" />}
                  <span className="align-middle">{item.label}</span>
                </DropdownItem>
              )}
            </Fragment>
          ))}
        </DropdownMenu>
      </Dropdown>
    </div>
  )
}

export default UserProfile
