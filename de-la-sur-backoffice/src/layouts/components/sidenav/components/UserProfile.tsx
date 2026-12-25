import { userDropdownItems } from '@/layouts/components/data'
import {Link} from "react-router";
import { Fragment } from 'react'
import { Dropdown, DropdownDivider, DropdownItem, DropdownMenu, DropdownToggle } from 'react-bootstrap'
import { TbSettings } from 'react-icons/tb'

import { useAuthContext } from '@/context/useAuthContext'
import { userFullName, userInitials, userRoleLabel } from '@/helpers/user-display'


const UserProfile = () => {
  const { removeSession, user } = useAuthContext()
  return (
    <div className="sidenav-user">
      <div className="d-flex justify-content-between align-items-center">
        <div>
          <Link to="/" className="link-reset">
            <span className="rounded-circle mb-2 avatar-md d-flex align-items-center justify-content-center bg-primary text-white fw-semibold" aria-hidden="true">{userInitials(user)}</span>
            <span className="sidenav-user-name fw-bold">{userFullName(user)}</span>
            <span className="fs-12 fw-semibold" data-lang="user-role">
              {userRoleLabel(user)}
            </span>
          </Link>
        </div>
        <Dropdown>
          <DropdownToggle
            as={'a'}
            role="button"
            aria-label="profile dropdown"
            className="dropdown-toggle drop-arrow-none link-reset sidenav-user-set-icon">
            <TbSettings className="fs-24 align-middle ms-1" />
          </DropdownToggle>

          <DropdownMenu>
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
    </div>
  )
}

export default UserProfile
