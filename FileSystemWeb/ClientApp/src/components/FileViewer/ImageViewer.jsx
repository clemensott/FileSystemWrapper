import React, {useEffect, useState} from 'react';
import Loading from '../Loading/Loading';
import './ImageViewer.css'
import formatUrl from '../../Helpers/formatUrl';

export default function ({path, thumbnailBase64, showThumbnail, onError}) {
    const [isLoading, setIsLoading] = useState(false);

    const resource = showThumbnail ? '/api/files/thumbnail' : '/api/files'
    const imageUrl = formatUrl({resource, path});
    const thumbnailUrl = `data:image/jpeg;base64,${thumbnailBase64}`;

    useEffect(() => {
        setIsLoading(true);
    }, [imageUrl]);

    return (
        <div className="image-container">
            <img src={thumbnailUrl} className={`image-content ${isLoading ? '' : 'd-none'}`} alt="thumbnail"/>
            <img src={imageUrl} className={`image-content ${isLoading ? 'd-none' : ''}`}
                 onLoad={() => setIsLoading(false)}
                 onError={() => {
                     setIsLoading(false);
                     onError && onError('An error occurred during loading of image');
                 }} alt="preview"/>

            <div className={isLoading ? 'center' : 'd-none'}>
                <Loading/>
            </div>
        </div>
    );
}