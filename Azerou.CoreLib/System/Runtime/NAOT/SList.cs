using System;
using System.Collections.Generic;

namespace System.Runtime.NAOT
{
    internal unsafe struct SList<T>
    {
        internal T* pHead;

        internal unsafe struct Iterator
        {
            internal T** ppCur;

            // C# forbids the overriding of the = operator (thank god), but as this is a C++
            // port, it's required to call this method before re-assigning a Iterator variable.
            internal Iterator* AssignFrom(Iterator* it)
            {
                ppCur = it->ppCur;

                fixed(Iterator* pThis = &this) {
                    return pThis;
                }
            }
        }

        //internal bool IsEmpty()
        //{
        //    return Begin() == End();
        //}

        internal T* GetHead()
        {
            return pHead;
        }

        //internal void PushHead(T* pItem)
        //{
        //    // NO_DAC();
        //    Begin().Insert(pItem);
        //}

        //internal void PushHeadInterlocked(T* pItem)
        //{
        //    //while (true) {
        //    //    *Traits::GetNextPtr(pItem) = *reinterpret_cast < T * volatile *> (&m_pHead);
        //    //    if (PalInterlockedCompareExchangePointer(
        //    //            reinterpret_cast < void * volatile *> (&m_pHead),
        //    //    reinterpret_cast<void*>(pItem),
        //    //    reinterpret_cast<void*>(*Traits::GetNextPtr(pItem))) == reinterpret_cast<void*>(*Traits::GetNextPtr(pItem)))
        //    //    {
        //    //        break;
        //    //    }
        //    //}
        //}

        //internal T* PopHead()
        //{
        //    T* pRet = *Begin();
        //    Begin().Remove();
        //    return pRet;
        //}

        //internal Iterator Begin()
        //{
        //    return new Iterator()
        //}
    }
}
