import React, {forwardRef, useImperativeHandle, useState} from 'react'
import {CButton, CModal, CModalHeader, CModalFooter, CModalBody, CModalTitle} from '@coreui/react';

const modal = forwardRef((props, ref) => {
    const [promise, setPromise] = useState(null);
    const [params, setParams] = useState(null);
    const closeDeleteModal = () => {
        promise?.resolve(false);
        setPromise(null);
    };

    useImperativeHandle(ref, () => ({
        show: (params) => {
            promise && promise.resolve(false);
            setParams(params);
            return new Promise(resolve => setPromise({resolve}));
        },
        close: closeDeleteModal,
    }));

    return (
        <CModal visible={!!promise} onClose={closeDeleteModal}>
            <CModalHeader>
                <CModalTitle>Delete share item</CModalTitle>
            </CModalHeader>
            <CModalBody>
                Are you sure you want to delete the share item?
                <br/>
                <b>{params ? params.name : null}</b>
            </CModalBody>
            <CModalFooter>
                <CButton color="danger" onClick={() => {
                    promise.resolve(true);
                    setPromise(null);
                    props.onDelete && props.onDelete(params);
                }}>Delete</CButton>{' '}
                <CButton color="secondary" onClick={closeDeleteModal}>Cancel</CButton>
            </CModalFooter>
        </CModal>
    );
});

export default modal;