--
-- PostgreSQL database dump
--

\restrict SDMnR1BmQzbfaQMHd0GoAdFkZaaWPtel3at2Fu6K8CYwykRfKoGphl9EVnsuHcY

-- Dumped from database version 17.12 (Debian 17.12-1.pgdg13+1)
-- Dumped by pg_dump version 17.12 (Debian 17.12-1.pgdg13+1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: MuayeneKayitlari; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."MuayeneKayitlari" (
    "Id" integer NOT NULL,
    "HastaId" integer,
    "Tarih" timestamp with time zone DEFAULT now() NOT NULL,
    "Sikayet" text,
    "Teshis" text,
    "Tedavi" text,
    "Notlar" text,
    "Durum" text DEFAULT ''::text NOT NULL,
    "HayvanAdi" character varying(150) DEFAULT ''::character varying NOT NULL,
    "Tur" character varying(100) DEFAULT ''::character varying NOT NULL,
    "UserId" integer,
    "SahipAdi" character varying(150),
    "Telefon" character varying(50),
    "KlinikId" integer
);


--
-- Name: MuayeneKayitlari_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."MuayeneKayitlari_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: MuayeneKayitlari_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."MuayeneKayitlari_Id_seq" OWNED BY public."MuayeneKayitlari"."Id";


--
-- Name: Roles; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Roles" (
    "Id" integer NOT NULL,
    "Name" character varying(100) NOT NULL
);


--
-- Name: Roles_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Roles_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Roles_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Roles_Id_seq" OWNED BY public."Roles"."Id";


--
-- Name: Users; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Users" (
    "Id" integer NOT NULL,
    "AdSoyad" character varying(150) DEFAULT ''::character varying NOT NULL,
    "Email" character varying(150) DEFAULT ''::character varying NOT NULL,
    "RoleId" integer,
    "FullName" character varying(150) DEFAULT ''::character varying NOT NULL,
    "PasswordHash" text DEFAULT ''::text NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL
);


--
-- Name: Users_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Users_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Users_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Users_Id_seq" OWNED BY public."Users"."Id";


--
-- Name: MuayeneKayitlari Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."MuayeneKayitlari" ALTER COLUMN "Id" SET DEFAULT nextval('public."MuayeneKayitlari_Id_seq"'::regclass);


--
-- Name: Roles Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Roles" ALTER COLUMN "Id" SET DEFAULT nextval('public."Roles_Id_seq"'::regclass);


--
-- Name: Users Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users" ALTER COLUMN "Id" SET DEFAULT nextval('public."Users_Id_seq"'::regclass);


--
-- Name: MuayeneKayitlari MuayeneKayitlari_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."MuayeneKayitlari"
    ADD CONSTRAINT "MuayeneKayitlari_pkey" PRIMARY KEY ("Id");


--
-- Name: Roles Roles_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Roles"
    ADD CONSTRAINT "Roles_pkey" PRIMARY KEY ("Id");


--
-- Name: Users Users_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_pkey" PRIMARY KEY ("Id");


--
-- PostgreSQL database dump complete
--

\unrestrict SDMnR1BmQzbfaQMHd0GoAdFkZaaWPtel3at2Fu6K8CYwykRfKoGphl9EVnsuHcY

