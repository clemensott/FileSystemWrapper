import React, {useEffect, useState} from 'react';
import {getFileType, getName, getParent} from '../../Helpers/Path';
import ImageViewer from './ImageViewer';
import TextViewer from './TextViewer';
import MediaViewer from './MediaViewer';
import PdfViewer from './PdfViewer';
import Loading from '../Loading/Loading';
import FileActionsDropdown from '../FSItem/FileActionsDropdown';
import useDeleteFileSystemItem from '../../Helpers/useDeleteFileSystemItem';
import API from '../../Helpers/API';
import './FileViewer.css';

export default function ({path, theme, onFileInfoLoaded, hideOpenFileLinkAction, onClose}) {
    const deleteFileSystemItem = useDeleteFileSystemItem();
    const [state] = useState({isUnmounted: false, loadIndex: 0});
    const [error, setError] = useState(null);
    const [contentError, setContentError] = useState(null);
    const [isLoading, setIsLoading] = useState(false);
    const [file, setFile] = useState(null);

    useEffect(() => {
        return () => {
            state.isUnmounted = true;
        };
    }, []);

    const setViewerError = (viewerError) => {
        if (!state.isUnmounted) setContentError(viewerError);
    }

    const updateFile = async () => {
        const currentIndex = ++state.loadIndex;
        let newFile = null;
        let newError = false;
        if (path) {
            try {
                setIsLoading(true);
                const response = await API.getFileInfo(path, true);

                if (response.ok) {
                    newFile = await response.json();
                    newFile.isFile = true;
                } else if (response.status === 403) {
                    newError = 'Forbidden to access file';
                } else if (response.status === 404) {
                    newError = 'File not found';
                } else if (response.status === 401) {
                    newError = 'Unauthorized. It seems like your are not logged in';
                } else {
                    newError = 'An error occured';
                }
            } catch (e) {
                console.log(e);
                newError = e.message;
            }
        }

        if (currentIndex === state.loadIndex && !state.isUnmounted) {
            onFileInfoLoaded && onFileInfoLoaded(newFile);
            setError(newError);
            setFile(newFile);
            setIsLoading(false);
        }
    }

    useEffect(() => {
        updateFile();
    }, [path]);
    
    const getFileName = ()=>{
        if(file){
            return file.name;
        }
        
        return getParent(path) ? getName(path) : null;
    }

    const renderContentError = (text) => {
        return (
            <label className={`file-viewer-content-error ${theme}`}>
                {text}
            </label>
        );
    }

    const renderViewer = () => {
        if (!file.permission.read) {
            return (
                <div className="text-center'">
                    <h3 className={`font-italic file-viewer-info-text ${theme}`}>
                        Not authorized for reading
                    </h3>
                </div>
            );
        }

        switch (getFileType(file.extension)) {
            case 'image':
                // Don't load thumbnail for GIFs because it would not be animated anymore.
                const isGif = file.extension.toUpperCase() === '.GIF';
                return <ImageViewer path={file.path} thumbnailBase64={file.thumbnailBase64} showThumbnail={!isGif} onError={setViewerError}/>;

            case 'text':
                return file.size <= 500 * 1024 ? (
                    <TextViewer path={file.path} onError={setViewerError}/>
                ) : renderContentError('File to big (> 500kB)');

            case 'audio':
                return <MediaViewer path={file.path} type="audio" onError={setViewerError}/>;

            case 'video':
                return <MediaViewer path={file.path} type="video" onError={setViewerError}/>;

            case 'pdf':
                return file.size <= 100 * 1024 * 1024 ? (
                    <PdfViewer path={file.path} onError={setViewerError}/>
                ) : renderContentError('File to big (> 100MB)');
        }

        return (
            <div className="text-center'">
                <h3 className={`font-italic file-viewer-info-text ${theme}`}>
                    No preview for this file available
                </h3>
            </div>
        );
    };
    
    const renderContent = () => {
        if (isLoading) {
            return (
                <div className="center">
                    <Loading/>
                </div>
            );
        }

        if (contentError) {
            return renderContentError(contentError);
        }

        return file ? renderViewer() : null;
    };

    if (error) {
        return (
            <div className="text-center'">
                <h3 className={`font-italic file-viewer-info-text ${theme}`}>
                    {error}
                </h3>
            </div>
        );
    }

    return (
        <div className="file-viewer-container">
            <div className="file-viewer-header-container">
                <div style={{flexGrow: 1}}/>
                <h4 className={`file-viewer-title ${theme}`}>{getFileName()}</h4>
                <div style={{flexGrow: 1}}/>
                <div className="m-1">
                    {file && (
                        <FileActionsDropdown file={file}
                                             title="Options"
                                             hideOpenFileLink={hideOpenFileLinkAction}
                                             onDelete={() => deleteFileSystemItem(
                                                 file,
                                                 onClose,
                                             )}/>
                    )}
                </div>
            </div>
            <div className="file-viewer-content-remaining">
                <div className="file-viewer-content-container">
                    <div className="file-viewer-content">
                        {renderContent()}
                    </div>
                </div>
            </div>
        </div>
    );
}