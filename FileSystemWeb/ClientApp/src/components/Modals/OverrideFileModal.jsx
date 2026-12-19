import React, {forwardRef, useImperativeHandle, useState} from 'react'
import {CButton, CModal, CModalHeader, CModalFooter, CModalBody, CModalTitle} from '@coreui/react';

const modal = forwardRef((props, ref) => {
    const [promise, setPromise] = useState(null);
    const [params, setParams] = useState(null);
    const closeModal = () => {
        promise?.resolve(false);
        setPromise(null);
    };

    useImperativeHandle(ref, () => ({
        show: (params) => {
            promise && promise.resolve(false);
            setParams(params);
            return new Promise(resolve => setPromise({resolve}));
        },
        close: closeModal,
    }));

    return (
        <CModal visible={!!promise} onClose={closeModal}>
            <CModalHeader>
                <CModalTitle>Override file?</CModalTitle>
            </CModalHeader>
            <CModalBody>
                A file with this name does already exist in this folder. Do you want to override this file?
                <br/>
                <b>{params ? params.name : null}</b>
            </CModalBody>
            <CModalFooter>
                <CButton color="danger" onClick={() => {
                    promise.resolve(true);
                    setPromise(null);
                }}>Override</CButton>{' '}
                <CButton color="secondary" onClick={closeModal}>Cancel</CButton>
            </CModalFooter>
        </CModal>
    );
});

export default modal; 