import React, {forwardRef, useImperativeHandle, useState} from 'react'
import {CButton, CModal, CModalHeader, CModalFooter, CModalBody, CModalTitle} from '@coreui/react';

const modal = forwardRef((props, ref) => {
    const [promise, setPromise] = useState(null);
    const [error, setError] = useState(null);
    const closeErrorModal = () => {
        promise?.resolve();
        setPromise(null);
    };

    useImperativeHandle(ref, () => ({
        show: (error) => {
            promise && promise.resolve(false);
            setError(error);
            return new Promise(resolve => setPromise({resolve}));
        },
        close: closeErrorModal,
    }));

    return (
        <CModal visible={!!promise} onClose={closeErrorModal}>
            <CModalHeader>
                <CModalTitle>An error occurred</CModalTitle>
            </CModalHeader>
            <CModalBody>
                {error}
            </CModalBody>
            <CModalFooter>
                <CButton color="primary" onClick={closeErrorModal}>Close</CButton>
            </CModalFooter>
        </CModal>
    );
});

export default modal; 