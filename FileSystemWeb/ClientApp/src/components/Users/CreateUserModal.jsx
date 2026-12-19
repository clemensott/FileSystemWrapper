import React, {forwardRef, useImperativeHandle, useState} from 'react';
import {
    CButton,
    CForm,
    CFormInput,
    CFormLabel,
    CFormSelect,
    CModal,
    CModalBody,
    CModalFooter,
    CModalHeader,
    CModalTitle
} from '@coreui/react';
import API from '../../Helpers/API';
import {useGlobalRefs} from '../../contexts/GlobalRefsContext';

const modal = forwardRef((props, ref) => {
    const {showErrorModal} = useGlobalRefs();
    const [promise, setPromise] = useState(null);
    const [roles, setRoles] = useState([]);
    const [username, setUsername] = useState('');
    const [isUsernameInvalid, setIsUsernameInvalid] = useState(false);
    const [password, setPassword] = useState('');
    const [isPasswordInvalid, setIsPasswordInvalid] = useState(false);
    const [roleIds, setRoleIds] = useState([]);

    const closeCreateModal = () => {
        promise?.resolve(false);
        setPromise(null);
    };

    async function loadRoles() {
        try {
            const res = await API.getAllRoles();
            if (res.ok) {
                setRoles(await res.json());
            } else {
                await showErrorModal('Could not find any role');
            }
        } catch (error) {
            await showErrorModal(error.message);
        }
    }

    useImperativeHandle(ref, () => ({
        show: (params) => {
            setUsername('');
            setPassword('');
            setRoleIds([]);
            loadRoles();
            promise && promise.resolve(false);
            return new Promise(resolve => setPromise({
                resolve,
                params
            }));
        },
        close: closeCreateModal,
    }));

    function handleSubmit() {
        setIsUsernameInvalid(!username);
        setIsPasswordInvalid(!password);

        if (username && password) {
            promise.resolve({
                userName: username,
                password,
                roleIds,
            });
            setPromise(null);
        }
    }

    return (
        <CModal visible={!!promise} onClose={closeCreateModal}>
            <CModalHeader>
                <CModalTitle>Create user</CModalTitle>
            </CModalHeader>
            <CModalBody>
                <CForm>
                    <div className="mb-3">
                        <CFormLabel htmlFor="username">Username</CFormLabel>
                        <CFormInput
                            id="username"
                            type="text"
                            invalid={isUsernameInvalid}
                            value={username}
                            onChange={e => setUsername(e.target.value)}
                        />
                    </div>
                    <div className="mb-3">
                        <CFormLabel htmlFor="password">Password</CFormLabel>
                        <CFormInput
                            id="password"
                            type="password"
                            invalid={isPasswordInvalid}
                            value={password}
                            onChange={e => setPassword(e.target.value)}
                        />
                    </div>
                    <div className="mb-3">
                        <CFormLabel htmlFor="roles">Roles</CFormLabel>
                        <CFormSelect
                            id="roles"
                            multiple
                            value={roleIds}
                            onChange={e => {
                                setRoleIds([...e.target.options].filter(option => option.selected).map(option => option.value));
                            }}
                        >
                            {roles.map((role) => (<option key={role.id} value={role.id}>{role.name}</option>))}
                        </CFormSelect>
                    </div>
                </CForm>
            </CModalBody>
            <CModalFooter>
                <CButton color="primary" onClick={handleSubmit}>Create</CButton>
                <CButton color="secondary" onClick={closeCreateModal}>Cancel</CButton>
            </CModalFooter>
        </CModal>
    );
});

export default modal;