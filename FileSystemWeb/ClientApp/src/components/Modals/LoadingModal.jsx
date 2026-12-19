import React, {forwardRef, useImperativeHandle, useState} from 'react'
import {CModal, CModalBody} from '@coreui/react';
import Loading from '../Loading/Loading';

const modal = forwardRef((props, ref) => {
    const [modalOpen, setModalOpen] = useState(false);

    useImperativeHandle(ref, () => ({
        show: () => setModalOpen(true),
        close: () => setModalOpen(false),
    }));

    return (
        <CModal visible={modalOpen}>
            <CModalBody>
                <div className="d-flex justify-content-center align-items-center"
                     style={{height: '300px'}}>
                    <Loading/>
                </div>
            </CModalBody>
        </CModal>
    );
});

export default modal; 