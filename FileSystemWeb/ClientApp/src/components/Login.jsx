import React, {useEffect, useState} from 'react';
import {useNavigate} from 'react-router-dom';
import API from '../Helpers/API';
import {CAlert, CButton, CForm, CFormInput, CFormLabel} from '@coreui/react';
import {setDocumentTitle} from '../Helpers/setDocumentTitle';
import {useAuth} from '../contexts/AuthContext';
import {useGlobalRefs} from '../contexts/GlobalRefsContext';

export default function () {
    const navigate = useNavigate();
    const {reloadUser} = useAuth();
    const {showLoadingModal, closeLoadingModal, showErrorModal} = useGlobalRefs();

    const [username, setUsername] = useState('');
    const [isUsernameInvalid, setIsUsernameInvalid] = useState(false);
    const [password, setPassword] = useState('');
    const [isPasswordInvalid, setIsPasswordInvalid] = useState(false);
    const [error, setError] = useState(null);

    useEffect(() => {
        setDocumentTitle('Login');
    }, []);

    async function submit() {
        setError(null);
        if (!username) setIsUsernameInvalid(true);
        if (!password) setIsPasswordInvalid(true);
        if (!username || !password) {
            return;
        }

        try {
            showLoadingModal();

            const response = await API.login(username, password, true);

            closeLoadingModal();
            if (response.ok) {
                await reloadUser();
                navigate('/');
            } else if (response.status === 400) {
                setError('Please enter a correct Username and password');
            } else {
                const text = await response.text();
                await showErrorModal(
                    <div>
                        Status: {response.status}
                        <br/>
                        {text}
                    </div>
                );
            }
        } catch (e) {
            closeLoadingModal();
            await showErrorModal(e.message);
        }
    }

    return (
        <div>
            <CForm onSubmit={e => {
                e.preventDefault();
                return submit();
            }}>
                <div className="mb-3">
                    <CFormLabel htmlFor="login-username">Username</CFormLabel>
                    <CFormInput
                        id="login-username"
                        type="text"
                        invalid={isUsernameInvalid}
                        value={username}
                        onChange={e => setUsername(e.target.value)}
                    />
                </div>
                <div className="mb-3">
                    <CFormLabel htmlFor="login-password">Password</CFormLabel>
                    <CFormInput
                        id="login-password"
                        type="password"
                        invalid={isPasswordInvalid}
                        value={password}
                        onChange={e => setPassword(e.target.value)}
                    />
                </div>

                <CAlert color="danger" dismissible visible={!!error} onClose={() => setError(null)}>
                    {error}
                </CAlert>

                <div>
                    <CButton color="primary" type="submit">Login</CButton>
                </div>
            </CForm>
        </div>
    );
}