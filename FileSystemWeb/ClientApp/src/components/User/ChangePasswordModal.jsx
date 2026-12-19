import React, {forwardRef, useImperativeHandle, useState} from 'react'
import {
    CAlert,
    CButton,
    CForm,
    CFormInput,
    CFormLabel,
    CModal,
    CModalBody,
    CModalFooter,
    CModalHeader,
    CModalTitle
} from '@coreui/react';
import API from '../../Helpers/API';

const modal = forwardRef((props, ref) => {
    const [promise, setPromise] = useState(null);
    const [successAlertVisible, setSuccessAlertVisible] = useState(false);
    const [errorAlertVisible, setErrorAlertVisible] = useState(false);
    const [oldPassword, setOldPassword] = useState('');
    const [isOldPasswordInvalid, setIsOldPasswordInvalid] = useState(false);
    const [newPassword, setNewPassword] = useState('');
    const [isNewPasswordInvalid, setIsNewPasswordInvalid] = useState(false);
    const [repeatPassword, setRepeatPassword] = useState('');
    const [isRepeatPasswordInvalid, setIsRepeatPasswordInvalid] = useState(false);

    const closeChangePasswordModal = () => {
        promise.resolve();
        setPromise(null);
    };
    const changePassword = async () => {
        setIsOldPasswordInvalid(!oldPassword);
        setIsNewPasswordInvalid(!newPassword);
        setIsRepeatPasswordInvalid(!repeatPassword || newPassword !== repeatPassword);

        if (oldPassword && newPassword && newPassword === repeatPassword) {
            setErrorAlertVisible(false);
            setSuccessAlertVisible(false);
            const res = await API.changePassword({oldPassword, newPassword});
            if (res.ok) setSuccessAlertVisible(true);
            else setErrorAlertVisible(true);
        }
    };

    useImperativeHandle(ref, () => ({
        show: () => {
            promise && promise.resolve(false);
            return new Promise(resolve => setPromise({
                resolve
            }));
        },
        close: closeChangePasswordModal,
    }));

    return (
        <CModal visible={!!promise} onClose={closeChangePasswordModal}>
            <CModalHeader>
                <CModalTitle>Change Password</CModalTitle>
            </CModalHeader>
            <CModalBody>
                <CAlert color="success" dismissible visible={successAlertVisible}
                        onClose={() => setSuccessAlertVisible(false)}>
                    Changed password successfully
                </CAlert>
                <CAlert color="danger" dismissible visible={errorAlertVisible}
                        onClose={() => setErrorAlertVisible(false)}>
                    An error occurred
                </CAlert>
                <CForm onSubmit={changePassword}>
                    <div className="mb-3">
                        <CFormLabel htmlFor="oldPassword">Old password</CFormLabel>
                        <CFormInput
                            id="oldPassword"
                            name="oldPassword"
                            type="password"
                            invalid={isOldPasswordInvalid}
                            value={oldPassword}
                            onChange={e => setOldPassword(e.target.value)}
                        />
                    </div>
                    <div className="mb-3">
                        <CFormLabel htmlFor="newPassword">New password</CFormLabel>
                        <CFormInput
                            id="newPassword"
                            name="newPassword"
                            type="password"
                            invalid={isNewPasswordInvalid}
                            value={newPassword}
                            onChange={e => setNewPassword(e.target.value)}
                        />
                    </div>
                    <div className="mb-3">
                        <CFormLabel htmlFor="repeatPassword">Repeat new password</CFormLabel>
                        <CFormInput
                            id="repeatPassword"
                            name="repeatPassword"
                            type="password"
                            invalid={isRepeatPasswordInvalid}
                            value={repeatPassword}
                            onChange={e => setRepeatPassword(e.target.value)}
                        />
                    </div>
                </CForm>
            </CModalBody>
            <CModalFooter>
                <CButton color="secondary" onClick={closeChangePasswordModal}>Cancel</CButton>
                <CButton color="danger" onClick={changePassword}>Change Password</CButton>
            </CModalFooter>
        </CModal>
    );
});

export default modal; 