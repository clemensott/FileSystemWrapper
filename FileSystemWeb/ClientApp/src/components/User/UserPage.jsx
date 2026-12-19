import React, {useEffect, useRef} from 'react';
import {CButton, CFormLabel} from '@coreui/react';
import {setDocumentTitle} from '../../Helpers/setDocumentTitle';
import ChangePasswordModal from './ChangePasswordModal';
import {useAuth} from '../../contexts/AuthContext';

export default function () {
    const {user} = useAuth();
    const changePasswordModal = useRef();

    useEffect(() => {
        setDocumentTitle('User');
    }, []);

    return (
        <div>
            <ChangePasswordModal ref={changePasswordModal}/>

            <CFormLabel>Username:</CFormLabel>
            <div>{user ? user.name : ''}</div>

            <CButton color="warning" className="float-end" onClick={() => {
                changePasswordModal.current.show();
            }}>
                <i className="fas fa-edit"/>{' '}Change Password
            </CButton>
        </div>
    );
}