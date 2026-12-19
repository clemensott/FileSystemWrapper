import React, {useState} from 'react';
import {
    CCollapse,
    CNavbar,
    CNavbarBrand,
    CNavbarNav,
    CNavbarToggler,
    CNavItem,
    CNavLink
} from '@coreui/react';
import {NavLink} from 'react-router-dom';
import {roles} from '../constants';
import {useAuth} from '../contexts/AuthContext';
import './NavMenu.css';

export default function () {
    const [collapsed, setCollapsed] = useState(true);
    const {user} = useAuth();

    const toggleCollapsed = () => setCollapsed(!collapsed);

    const authUrl = user ? '/logout' : '/login';
    const authTitle = user ? 'Logout' : 'Login';

    return (
        <header>
            <CNavbar expand="sm" container="sm" colorScheme="light"
                     className="bg-white border-bottom box-shadow mb-3">
                <CNavbarBrand as={NavLink} to="/">Home</CNavbarBrand>
                <CNavbarToggler onClick={toggleCollapsed} className="me-2"/>
                <CCollapse className="navbar-collapse d-sm-inline-flex flex-sm-row-reverse" visible={!collapsed}>
                    <CNavbarNav>
                        {user ? (
                            <CNavItem>
                                <CNavLink as={NavLink} className="text-dark" to="/user">User</CNavLink>
                            </CNavItem>
                        ) : null}
                        {user && user.roles.includes(roles.USER_MANAGER) ? (
                            <CNavItem>
                                <CNavLink as={NavLink} className="text-dark" to="/users">Users</CNavLink>
                            </CNavItem>
                        ) : null}
                        {user && user.roles.includes(roles.SHARE_MANAGER) ? (
                            <CNavItem>
                                <CNavLink as={NavLink} className="text-dark" to="/share">Shares</CNavLink>
                            </CNavItem>
                        ) : null}
                        <CNavItem>
                            <CNavLink as={NavLink} className="text-dark" to={authUrl}>{authTitle}</CNavLink>
                        </CNavItem>
                    </CNavbarNav>
                </CCollapse>
            </CNavbar>
        </header>
    );
}
