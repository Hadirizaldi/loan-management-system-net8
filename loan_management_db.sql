--
-- PostgreSQL database dump
--

-- Dumped from database version 16.3 (Debian 16.3-1.pgdg120+1)
-- Dumped by pg_dump version 16.3 (Debian 16.3-1.pgdg120+1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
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
-- Name: __EFMigrationsHistory; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL
);


ALTER TABLE public."__EFMigrationsHistory" OWNER TO postgres;

--
-- Name: pengajuan_kredit; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.pengajuan_kredit (
    id uuid NOT NULL,
    plafon numeric(18,2) NOT NULL,
    bunga numeric(5,2) NOT NULL,
    tenor integer NOT NULL,
    angsuran numeric(18,2),
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    user_id uuid DEFAULT '00000000-0000-0000-0000-000000000000'::uuid NOT NULL
);


ALTER TABLE public.pengajuan_kredit OWNER TO postgres;

--
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    id uuid NOT NULL,
    name character varying(100) NOT NULL,
    email character varying(255) NOT NULL,
    password_hash character varying(255) NOT NULL,
    email_verified_at timestamp with time zone,
    last_login_at timestamp with time zone,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL
);


ALTER TABLE public.users OWNER TO postgres;

--
-- Data for Name: __EFMigrationsHistory; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") FROM stdin;
20260312181132_InitialCreate	8.0.10
20260312184407_AddUserTableAndLoanRelation	8.0.10
20260314124854_UpdatePlafonAngsuranPrecision	8.0.10
\.


--
-- Data for Name: pengajuan_kredit; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.pengajuan_kredit (id, plafon, bunga, tenor, angsuran, created_at, updated_at, user_id) FROM stdin;
500ad24d-7283-4a7a-8bf9-e8465f302031	5000000.00	1.20	5	\N	2026-03-12 18:53:28.363458+00	2026-03-12 19:03:36.158074+00	8623456e-14f5-4107-8d69-ac601d5d314d
e478e7ab-46d4-4b35-bb0d-26554785dda6	15000000.00	12.00	30	581221.70	2026-03-14 11:18:55.248578+00	2026-03-14 11:18:55.248593+00	8623456e-14f5-4107-8d69-ac601d5d314d
\.


--
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.users (id, name, email, password_hash, email_verified_at, last_login_at, is_active, created_at, updated_at) FROM stdin;
8623456e-14f5-4107-8d69-ac601d5d314d	Test User	test@skyworx.com	$2a$11$U2VxCOqwA3AkTOxQz.YkIeOCmnEenIRaJphBK.YqUV0P/MlEl17JW	\N	2026-03-14 14:01:45.976401+00	t	2026-03-12 18:14:26.494759+00	2026-03-14 14:01:45.976449+00
bd061f29-9fff-4e7a-a30d-8c455b4f32bf	Testing User	test@account.com	$2a$11$Q5uK.0bfpXj77MafJfee2.0XDJgPOy27UsAB0cSwb9Jos53/EH.DS	\N	\N	t	2026-03-14 14:02:40.671823+00	2026-03-14 14:02:40.671823+00
\.


--
-- Name: __EFMigrationsHistory PK___EFMigrationsHistory; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."__EFMigrationsHistory"
    ADD CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId");


--
-- Name: pengajuan_kredit PK_pengajuan_kredit; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pengajuan_kredit
    ADD CONSTRAINT "PK_pengajuan_kredit" PRIMARY KEY (id);


--
-- Name: users PK_users; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT "PK_users" PRIMARY KEY (id);


--
-- Name: IX_pengajuan_kredit_user_id; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_pengajuan_kredit_user_id" ON public.pengajuan_kredit USING btree (user_id);


--
-- Name: idx_pengajuan_kredit_plafon; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_pengajuan_kredit_plafon ON public.pengajuan_kredit USING btree (plafon);


--
-- Name: idx_pengajuan_kredit_tenor; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_pengajuan_kredit_tenor ON public.pengajuan_kredit USING btree (tenor);


--
-- Name: idx_users_email_unique; Type: INDEX; Schema: public; Owner: postgres
--

CREATE UNIQUE INDEX idx_users_email_unique ON public.users USING btree (email);


--
-- Name: idx_users_is_active; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_is_active ON public.users USING btree (is_active);


--
-- Name: pengajuan_kredit FK_pengajuan_kredit_users_user_id; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pengajuan_kredit
    ADD CONSTRAINT "FK_pengajuan_kredit_users_user_id" FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--

